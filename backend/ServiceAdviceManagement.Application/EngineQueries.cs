namespace ServiceAdviceManagement.Application;

public sealed record EngineDto(Guid Id, string SerialNumber, string Model, int OperationalHours,
    Guid DealershipId, string DealershipName);

public sealed class EngineQueries(IStore store)
{
    public IReadOnlyList<EngineDto> List(CurrentUser user)
    {
        if (user.Role is not (Roles.Analyst or Roles.Manager)) throw new RequestException(403, "Din roll får inte läsa motorkatalogen.");
        var engines = user.Role == Roles.Analyst ? store.Engines : store.Engines.Where(x => x.DealershipId == user.DealershipId);
        return (from engine in engines join dealer in store.Dealerships on engine.DealershipId equals dealer.Id
            orderby engine.SerialNumber select new EngineDto(engine.Id, engine.SerialNumber, engine.Model,
                engine.OperationalHours, engine.DealershipId, dealer.Name)).ToList();
    }
}
