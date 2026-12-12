using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries;

public sealed record AdviceEventDto(Guid Id, string EventType, Guid ActorId, string ActorName, DateTime OccurredAtUtc);
public sealed record GetAdviceEventsQuery(Guid AdviceId, CurrentUser User) : IQuery<IReadOnlyList<AdviceEventDto>>;
