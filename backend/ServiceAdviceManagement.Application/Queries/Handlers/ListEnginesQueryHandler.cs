using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Queries;

namespace ServiceAdviceManagement.Application.Queries.Handlers;

public sealed class ListEnginesQueryHandler(IStore store) : IQueryHandler<ListEnginesQuery, IReadOnlyList<EngineDto>>
{
    public Task<IReadOnlyList<EngineDto>> Handle(ListEnginesQuery query, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = query.User;
        if (user.Role is not (Roles.Analyst or Roles.Manager)) throw new RequestException(403, "Din roll får inte läsa motorkatalogen.");
        var engines = user.Role == Roles.Analyst ? store.Engines : store.Engines.Where(x => x.DealershipId == user.DealershipId);
        IReadOnlyList<EngineDto> result = (from engine in engines
                                           join dealer in store.Dealerships on engine.DealershipId equals dealer.Id
                                           orderby engine.SerialNumber
                                           select new EngineDto(engine.Id, engine.SerialNumber, engine.Model,
                                               engine.OperationalHours, engine.DealershipId, dealer.Name)).ToList();
        return Task.FromResult(result);
    }
}
