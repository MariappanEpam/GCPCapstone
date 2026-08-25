using System.Collections.Concurrent;
using Etstcc.Application;
using Etstcc.Domain;

namespace Etstcc.Infrastructure;

public sealed class InMemoryBookingStore : IBookingStore
{
    private readonly object sync = new();
    private readonly List<Event> events = [new Event
    {
        Id = "evt-midsummer", Title = "A Midsummer Night's Dream", Venue = "Play Theatre", Published = true,
        StartsAt = DateTimeOffset.UtcNow.AddDays(7), DurationMinutes = 135, Price = 24.50m,
        Seats = Enumerable.Range(1, 24).Select(number => new Seat($"A{number}", $"A{number}")).ToList()
    }];
    private readonly ConcurrentDictionary<string, Booking> bookings = new();
    private readonly ConcurrentDictionary<string, string> idempotency = new();

    public IReadOnlyList<Event> ListPublishedEvents() => events.Where(item => item.Published).ToList();
    public Event? GetEvent(string eventId) => events.SingleOrDefault(item => item.Id == eventId && item.Published);
    public Booking? GetBooking(string reference) => bookings.TryGetValue(reference, out var booking) ? booking : null;
    public Booking? GetByIdempotency(string key) => idempotency.TryGetValue(key, out var reference) ? GetBooking(reference) : null;

    public Booking CreateHold(string eventId, string email, IReadOnlyList<string> seatIds, string key, DateTimeOffset now, TimeSpan duration)
    {
        lock (sync)
        {
            var existing = GetByIdempotency(key);
            if (existing is not null)
            {
                if (existing.EventId != eventId || !string.Equals(existing.CustomerEmail, email, StringComparison.OrdinalIgnoreCase) || !existing.SeatIds.OrderBy(seat => seat, StringComparer.Ordinal).SequenceEqual(seatIds.OrderBy(seat => seat, StringComparer.Ordinal)))
                    throw new DomainException("idempotency_key_conflict", "The idempotency key was already used for a different booking request.", 409);
                return existing;
            }
            var scheduledEvent = GetEvent(eventId) ?? throw new DomainException("event_not_found", "Published event was not found.", 404);
            var validSeats = scheduledEvent.Seats.Select(seat => seat.Id).ToHashSet();
            if (seatIds.Any(seat => !validSeats.Contains(seat))) throw new DomainException("seat_not_found", "One or more seats do not exist.", 400);
            ExpireHolds(now);
            var occupied = bookings.Values.Any(booking => booking.EventId == eventId && booking.Status is BookingStatus.Held or BookingStatus.Confirmed && booking.SeatIds.Intersect(seatIds).Any());
            if (occupied) throw new DomainException("seats_unavailable", "One or more selected seats are unavailable.", 409);
            var booking = new Booking { Reference = $"PB-{Guid.NewGuid():N}"[..15].ToUpperInvariant(), EventId = eventId, CustomerEmail = email, SeatIds = seatIds, CreatedAt = now, HoldExpiresAt = now.Add(duration), Status = BookingStatus.Held };
            bookings[booking.Reference] = booking;
            idempotency[key] = booking.Reference;
            return booking;
        }
    }

    public bool Confirm(string reference, DateTimeOffset now)
    {
        lock (sync)
        {
            ExpireHolds(now);
            if (!bookings.TryGetValue(reference, out var booking) || booking.Status != BookingStatus.Held) return false;
            booking.Status = BookingStatus.Confirmed;
            booking.HoldExpiresAt = null;
            return true;
        }
    }

    public object Occupancy(string eventId, DateTimeOffset now)
    {
        lock (sync)
        {
            ExpireHolds(now);
            var scheduledEvent = events.SingleOrDefault(item => item.Id == eventId);
            if (scheduledEvent is null) throw new DomainException("event_not_found", "Event was not found.", 404);
            var claimed = bookings.Values.Where(item => item.EventId == eventId && item.Status is BookingStatus.Held or BookingStatus.Confirmed).SelectMany(item => item.SeatIds).ToHashSet();
            return new { eventId, capacity = scheduledEvent.Seats.Count, claimed = claimed.Count, available = scheduledEvent.Seats.Count - claimed.Count, seats = scheduledEvent.Seats.Select(seat => new { seat.Id, seat.Label, available = !claimed.Contains(seat.Id) }) };
        }
    }

    private void ExpireHolds(DateTimeOffset now)
    {
        foreach (var booking in bookings.Values.Where(item => item.Status == BookingStatus.Held && item.HoldExpiresAt <= now)) booking.Status = BookingStatus.Expired;
    }
}
