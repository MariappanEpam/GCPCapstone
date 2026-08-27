using Etstcc.Application;
using Etstcc.Domain;
using Etstcc.Infrastructure;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IBookingStore, InMemoryBookingStore>();
builder.Services.AddSingleton<BookingService>();
builder.Services.AddOpenApi();
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? ["http://localhost:5173"];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
app.Use(async (context, next) =>
{
    var correlationId = context.Request.Headers.TryGetValue("X-Correlation-ID", out var supplied) && !string.IsNullOrWhiteSpace(supplied) ? supplied.ToString() : Guid.NewGuid().ToString("N");
    context.Response.Headers["X-Correlation-ID"] = correlationId;
    await next(context);
});
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var (status, code, detail) = exception is DomainException domain ? (domain.Status, domain.Code, domain.Message) : (500, "internal_error", "An unexpected error occurred.");
    context.Response.StatusCode = status;
    context.Response.ContentType = "application/problem+json";
    await context.Response.WriteAsJsonAsync(new { type = $"https://httpstatuses.com/{status}", title = code, status, detail, correlationId = context.Response.Headers["X-Correlation-ID"].ToString() });
}));
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).WithName("Health");
app.MapGet("/ready", (IBookingStore store) => Results.Ok(new { status = "ready", events = store.ListPublishedEvents().Count })).WithName("Readiness");
app.MapGet("/api/events", (IBookingStore store) => Results.Ok(store.ListPublishedEvents().Select(ToEventSummary)));
app.MapGet("/api/events/{eventId}", (string eventId, IBookingStore store) => store.GetEvent(eventId) is { } item ? Results.Ok(ToEventDetails(item)) : Results.NotFound());
app.MapGet("/api/events/{eventId}/availability", (string eventId, IBookingStore store) => Results.Ok(store.Occupancy(eventId, DateTimeOffset.UtcNow)));
app.MapPost("/api/bookings/holds", (HoldRequest request, HttpRequest http, BookingService service) =>
{
    var key = http.Headers["Idempotency-Key"].ToString();
    var booking = service.Hold(request.EventId, request.CustomerEmail, request.SeatIds, key, DateTimeOffset.UtcNow, request.Department);
    return Results.Created($"/api/bookings/{booking.Reference}", booking);
});
app.MapPost("/api/bookings/{reference}/confirm", (string reference, BookingService service) => Results.Ok(service.Confirm(reference, DateTimeOffset.UtcNow)));
app.MapGet("/api/bookings/{reference}", (string reference, IBookingStore store) => store.GetBooking(reference) is { } booking ? Results.Ok(booking) : Results.NotFound());
app.MapGet("/api/staff/events/{eventId}/occupancy", (string eventId, HttpRequest request, IBookingStore store) =>
{
    if (!IsStaff(request, app)) return Results.Problem(statusCode: 403, title: "forbidden", detail: "The theatre-manager role is required.");
    return Results.Ok(store.Occupancy(eventId, DateTimeOffset.UtcNow));
});
app.MapGet("/api/staff/reports/bookings", (HttpRequest request, IBookingStore store, DateTimeOffset? from, DateTimeOffset? to, string? groupBy) =>
{
    if (!IsStaff(request, app)) return Results.Problem(statusCode: 403, title: "forbidden", detail: "The theatre-manager role is required.");
    var period = ParsePeriod(from, to);
    var grouping = groupBy ?? "Date";
    return Results.Ok(new { from = period.From, to = period.To, groupBy = grouping, rows = store.BookingReport(period, grouping) });
});
app.MapGet("/api/staff/reports/utilization", (HttpRequest request, IBookingStore store, DateTimeOffset? from, DateTimeOffset? to) =>
{
    if (!IsStaff(request, app)) return Results.Problem(statusCode: 403, title: "forbidden", detail: "The theatre-manager role is required.");
    var period = ParsePeriod(from, to);
    return Results.Ok(new { from = period.From, to = period.To, rows = store.UtilizationReport(period) });
});
app.MapGet("/api/staff/reports/cancellations", (HttpRequest request, IBookingStore store, DateTimeOffset? from, DateTimeOffset? to) =>
{
    if (!IsStaff(request, app)) return Results.Problem(statusCode: 403, title: "forbidden", detail: "The theatre-manager role is required.");
    var period = ParsePeriod(from, to);
    return Results.Ok(new { from = period.From, to = period.To, rows = store.CancellationReport(period) });
});
app.Run();

static bool IsStaff(HttpRequest request, WebApplication app) => app.Environment.IsDevelopment() && string.Equals(request.Headers["X-Role"].ToString(), "theatre-manager", StringComparison.OrdinalIgnoreCase);
static ReportPeriod ParsePeriod(DateTimeOffset? from, DateTimeOffset? to) => new(from ?? DateTimeOffset.UtcNow.AddYears(-1), to ?? DateTimeOffset.UtcNow.AddDays(1));
static object ToEventSummary(Etstcc.Domain.Event item) => new { item.Id, item.Title, item.StartsAt, item.DurationMinutes, item.Price, item.Venue };
static object ToEventDetails(Etstcc.Domain.Event item) => new { item.Id, item.Title, item.StartsAt, item.DurationMinutes, item.Price, item.Venue, capacity = item.Seats.Count };
public sealed record HoldRequest(string EventId, string CustomerEmail, IReadOnlyList<string> SeatIds, string? Department);
public partial class Program { }
