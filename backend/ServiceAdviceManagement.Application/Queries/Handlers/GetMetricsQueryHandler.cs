using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Domain;

namespace ServiceAdviceManagement.Application.Queries.Handlers;

public sealed class GetMetricsQueryHandler(IStore store, BusinessRules rules) : IQueryHandler<GetMetricsQuery, MetricsDto>
{
    public Task<MetricsDto> Handle(GetMetricsQuery query, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        AdviceAccess.RequireRole(query.User, Roles.Analyst);
        var total = store.Advice.Count();
        if (rules.MetricsPeriod != "AllTime" || rules.IncludeCancelledInResponseRate is null)
            return Task.FromResult(new MetricsDto(false, "Avgränsning ej fastställd",
                "Mätperiod och återkallade råds behandling behöver fastställas och konfigureras (O9).",
                null, null, 95m, total));
        var sent = store.Advice.Count(x => rules.IncludeCancelledInResponseRate == true || x.Status != "Cancelled");
        var reported = store.Reports.Count();
        var confirmed = store.Reports.Count(x => x.InspectionOutcome == "Confirmed");
        return Task.FromResult(new MetricsDto(true,
            "All tid · samtliga analytiker · återkallade råd " + (rules.IncludeCancelledInResponseRate == true ? "ingår" : "ingår inte") + " i skickade",
            null, new MetricDto(reported, sent, MetricsRules.Percentage(reported, sent)),
            new MetricDto(confirmed, reported, MetricsRules.Percentage(confirmed, reported)), 95m, total));
    }
}
