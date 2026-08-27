using System;
using System.Linq;
using Etstcc.Application;
using Etstcc.Domain;
using Etstcc.Infrastructure;
using Xunit;

namespace Etstcc.Api.Tests;

public class BookingTests
{
    private static readonly DateTimeOffset now = new(2026, 8, 25, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Rejects_conflicting_seats() {
        var service = new BookingService(new InMemoryBookingStore());
        service.Hold("evt-midsummer", "one@example.com", ["A1"], "one", now);
        var error = Assert.Throws<DomainException>(() => service.Hold("evt-midsummer", "two@example.com", ["A1"], "two", now));
        Assert.Equal("seats_unavailable", error.Code);
    }

    [Fact]
    public void Expired_hold_cannot_be_confirmed() {
        var store = new InMemoryBookingStore(); var service = new BookingService(store);
        var booking = service.Hold("evt-midsummer", "one@example.com", ["A2"], "expiry", now);
        var error = Assert.Throws<DomainException>(() => service.Confirm(booking.Reference, now.AddMinutes(11)));
        Assert.Equal("booking_not_confirmable", error.Code);
    }

    [Fact]
    public void Same_idempotency_key_returns_same_hold() {
        var service = new BookingService(new InMemoryBookingStore());
        var first = service.Hold("evt-midsummer", "one@example.com", ["A3"], "repeat", now);
        var second = service.Hold("evt-midsummer", "one@example.com", ["A3"], "repeat", now.AddMinutes(1));
        Assert.Equal(first.Reference, second.Reference);
    }

    [Fact]
    public void Reused_idempotency_key_with_different_request_is_rejected() {
        var service = new BookingService(new InMemoryBookingStore());
        service.Hold("evt-midsummer", "one@example.com", ["A6"], "conflict", now);
        var error = Assert.Throws<DomainException>(() => service.Hold("evt-midsummer", "one@example.com", ["A7"], "conflict", now));
        Assert.Equal("idempotency_key_conflict", error.Code);
    }

    [Fact]
    public void Reordered_seats_with_same_idempotency_key_returns_same_hold() {
        var service = new BookingService(new InMemoryBookingStore());
        var first = service.Hold("evt-midsummer", "one@example.com", ["A8", "A9"], "reordered", now);
        var second = service.Hold("evt-midsummer", "one@example.com", ["A9", "A8"], "reordered", now);
        Assert.Equal(first.Reference, second.Reference);
    }

    [Fact]
    public void Missing_seats_are_rejected_as_validation_errors() {
        var service = new BookingService(new InMemoryBookingStore());
        var error = Assert.Throws<DomainException>(() => service.Hold("evt-midsummer", "one@example.com", null, "missing-seats", now));
        Assert.Equal("invalid_seats", error.Code);
    }

    [Fact]
    public void Availability_decreases_when_a_hold_is_created() {
        var store = new InMemoryBookingStore(); var service = new BookingService(store);
        service.Hold("evt-midsummer", "one@example.com", ["A4", "A5"], "availability", now);
        var occupancy = store.Occupancy("evt-midsummer", now).ToString()!;
        Assert.Contains("available = 22", occupancy);
    }

    [Fact]
    public void Booking_report_groups_by_date_and_department() {
        var store = new InMemoryBookingStore(); var service = new BookingService(store);
        var reportNow = DateTimeOffset.UtcNow;
        service.Hold("evt-midsummer", "one@example.com", ["A10", "A11"], "report-date", reportNow, "Drama");

        var byDate = store.BookingReport(new ReportPeriod(reportNow.AddYears(-1), reportNow.AddYears(1)), "Date");
        var byDepartment = store.BookingReport(new ReportPeriod(reportNow.AddYears(-1), reportNow.AddYears(1)), "Department");

        Assert.Equal(2, byDate.Single().SeatCount);
        Assert.Equal("Drama", byDepartment.Single().Group);
    }

    [Fact]
    public void Utilization_report_returns_usage_and_occupancy() {
        var store = new InMemoryBookingStore(); var service = new BookingService(store);
        var reportNow = DateTimeOffset.UtcNow;
        service.Hold("evt-midsummer", "one@example.com", ["A12"], "report-utilization", reportNow);

        var row = store.UtilizationReport(new ReportPeriod(reportNow.AddYears(-1), reportNow.AddYears(1))).Single();

        Assert.Equal(1, row.Usage);
        Assert.Equal(24, row.Capacity);
        Assert.Equal(4.17m, row.OccupancyPercent);
    }

    [Fact]
    public void Invalid_booking_report_group_is_rejected() {
        var store = new InMemoryBookingStore();
        var error = Assert.Throws<DomainException>(() => store.BookingReport(new ReportPeriod(now.AddDays(-1), now.AddDays(1)), "Status"));
        Assert.Equal("invalid_report_group", error.Code);
    }
}
