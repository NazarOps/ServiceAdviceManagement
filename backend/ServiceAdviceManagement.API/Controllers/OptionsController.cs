using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Domain;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize]
[Route("api/options")]
public sealed class OptionsController(BusinessRules rules, TimeProvider time) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        today = string.IsNullOrWhiteSpace(rules.CalendarTimeZoneId) ? (DateOnly?)null : rules.BusinessDate(time.GetUtcNow().UtcDateTime),
        rules.CalendarTimeZoneId,
        rules.MinimumWorkDurationMinutes,
        rules.TechnicianOpenStatuses,
        rules.IncludeCancelledInResponseRate,
        rules.MetricsPeriod,
        deadlineDays = AdviceRules.DeadlineDays
    });
}
