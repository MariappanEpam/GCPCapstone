using Etstcc.Domain;

namespace Etstcc.Application;

public interface IBookingStore
{
    IReadOnlyList<Event> ListPublishedEvents();
    Event? GetEvent(string eventId);
    Booking? GetBooking(string reference);
    Booking? GetByIdempotency(string key);
    Booking CreateHold(string eventId, string customerEmail, IReadOnlyList<string> seatIds, string idempotencyKey, DateTimeOffset now, TimeSpan holdDuration, string? department = null);
    bool Confirm(string reference, DateTimeOffset now);
    object Occupancy(string eventId, DateTimeOffset now);
    IReadOnlyList<BookingReportRow> BookingReport(ReportPeriod period, string groupBy);
    IReadOnlyList<UtilizationReportRow> UtilizationReport(ReportPeriod period);
    IReadOnlyList<CancellationReportRow> CancellationReport(ReportPeriod period);
}

public sealed class BookingService(IBookingStore store)
{
    public Booking Hold(string eventId, string email, IReadOnlyList<string>? seats, string idempotencyKey, DateTimeOffset now, string? department = null)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey)) throw new DomainException("idempotency_key_required", "Idempotency-Key is required.", 400);
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) throw new DomainException("invalid_email", "A valid customer email is required.", 400);
        if (seats is null || seats.Count == 0 || seats.Distinct().Count() != seats.Count) throw new DomainException("invalid_seats", "At least one unique seat is required.", 400);
        return store.CreateHold(eventId, email, seats, idempotencyKey, now, TimeSpan.FromMinutes(10), department);
    }

    public Booking Confirm(string reference, DateTimeOffset now)
    {
        if (!store.Confirm(reference, now)) throw new DomainException("booking_not_confirmable", "The hold is missing, expired, cancelled, or already confirmed.", 409);
        return store.GetBooking(reference)!;
    }
}

public sealed class DomainException(string code, string message, int status) : Exception(message)
{
    public string Code { get; } = code;
    public int Status { get; } = status;
}
