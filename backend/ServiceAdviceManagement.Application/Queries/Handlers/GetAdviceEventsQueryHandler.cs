using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries.Handlers;

public sealed class GetAdviceEventsQueryHandler(IStore store, AdviceAccess access)
    : IQueryHandler<GetAdviceEventsQuery, IReadOnlyList<AdviceEventDto>>
{
    public Task<IReadOnlyList<AdviceEventDto>> Handle(GetAdviceEventsQuery query, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        access.Find(query.AdviceId, query.User);
        IReadOnlyList<AdviceEventDto> events = (from item in store.Events
                                                join user in store.Users on item.ActorId equals user.Id
                                                where item.ServiceAdviceId == query.AdviceId
                                                orderby item.OccurredAtUtc, item.Id
                                                select new AdviceEventDto(item.Id, item.EventType, item.ActorId, user.UserName, item.OccurredAtUtc)).ToList();
        return Task.FromResult(events);
    }
}
