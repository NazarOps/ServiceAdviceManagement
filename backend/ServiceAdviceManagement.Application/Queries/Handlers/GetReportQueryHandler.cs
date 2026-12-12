using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries.Handlers;

public sealed class GetReportQueryHandler(IStore store, AdviceAccess access) : IQueryHandler<GetReportQuery, ServiceReportDto>
{
    public Task<ServiceReportDto> Handle(GetReportQuery query, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        access.Find(query.AdviceId, query.User);
        var report = (from item in store.Reports
                      join user in store.Users on item.ReportedById equals user.Id
                      where item.ServiceAdviceId == query.AdviceId
                      select new ServiceReportDto(item.Id, item.ServiceAdviceId,
                          item.ReportedById, user.UserName, item.InspectionOutcome, item.ResolutionOutcome, item.Findings,
                          item.ActionsTaken, item.WorkDurationMinutes, item.Explanation, item.ReportedAtUtc)).SingleOrDefault()
            ?? throw new RequestException(404, "Rapport saknas.");
        return Task.FromResult(report);
    }
}
