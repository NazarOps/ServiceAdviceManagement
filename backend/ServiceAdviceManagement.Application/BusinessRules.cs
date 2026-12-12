namespace ServiceAdviceManagement.Application;

// Open questions stay configurable and have no silently chosen production defaults.
public sealed class BusinessRules
{
    public string? CalendarTimeZoneId { get; set; }
    public string[] TechnicianOpenStatuses { get; set; } = [];
    public int? MinimumWorkDurationMinutes { get; set; }
    public bool? IncludeCancelledInResponseRate { get; set; }
    public string? MetricsPeriod { get; set; }

    public DateOnly BusinessDate(DateTime utc)
    {
        if (string.IsNullOrWhiteSpace(CalendarTimeZoneId))
            throw new RequestException(503, "Kalenderns tidszon behöver fastställas och konfigureras (O16).");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.FindSystemTimeZoneById(CalendarTimeZoneId)));
    }
}
