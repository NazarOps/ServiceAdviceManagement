using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries;

public sealed record GetReportQuery(Guid AdviceId, CurrentUser User) : IQuery<ServiceReportDto>;
