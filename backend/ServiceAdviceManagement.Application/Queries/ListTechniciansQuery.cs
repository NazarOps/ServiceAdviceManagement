using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries;

public sealed record TechnicianDto(Guid Id, string UserName);
public sealed record ListTechniciansQuery(CurrentUser User) : IQuery<IReadOnlyList<TechnicianDto>>;
