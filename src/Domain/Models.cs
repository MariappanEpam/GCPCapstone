namespace Etstcc.Domain;

public enum BookingStatus { Held, Confirmed, Expired, Cancelled }

public sealed record Seat(string Id, string Label);
public sealed record EventSeat(string EventId, string SeatId, string? BookingReference);

public sealed class Event
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required DateTimeOffset StartsAt { get; init; }
    public int DurationMinutes { get; init; }
    public decimal Price { get; init; }
    public required string Venue { get; init; }
    public bool Published { get; set; }
    public List<Seat> Seats { get; init; } = [];
}

public sealed class Booking
{
    public required string Reference { get; init; }
    public required string EventId { get; init; }
    public required string CustomerEmail { get; init; }
    public string Department { get; init; } = "Unassigned";
    public required IReadOnlyList<string> SeatIds { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? HoldExpiresAt { get; set; }
    public BookingStatus Status { get; set; }
}

public sealed record ReportPeriod(DateTimeOffset From, DateTimeOffset To);
public sealed record BookingReportRow(string Group, int BookingCount, int SeatCount);
public sealed record UtilizationReportRow(string Month, int Usage, int Capacity, decimal OccupancyPercent);
public sealed record CancellationReportRow(string Month, int Cancellations);
