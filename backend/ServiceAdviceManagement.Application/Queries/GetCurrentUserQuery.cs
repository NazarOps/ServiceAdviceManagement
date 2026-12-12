using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries;

public sealed record GetCurrentUserQuery(Guid Id) : IQuery<CurrentUser>;
