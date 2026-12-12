using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries;

public sealed record GetAdviceQuery(Guid Id, CurrentUser User) : IQuery<AdviceDto>;
public sealed record ListAdviceQuery(CurrentUser User, int Page = 1, int PageSize = 20,
    string? Status = null) : IQuery<Page<AdviceDto>>;
public sealed record ListEnginesQuery(CurrentUser User) : IQuery<IReadOnlyList<EngineDto>>;
