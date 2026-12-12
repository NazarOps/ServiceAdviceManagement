using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Application;

public sealed class AdviceWriter(IStore store, AdviceAccess access, TimeProvider time)
{
    public DateTime Now => time.GetUtcNow().UtcDateTime;

    public ServiceAdvice Require(Guid id, CurrentUser user, string role, Guid version, string status)
    {
        AdviceAccess.RequireRole(user, role);
        var advice = access.Find(id, user);
        if (version == Guid.Empty) throw new RequestException(400, "Version måste anges.");
        if (advice.Version != version || advice.Status != status)
            throw new RequestException(409, "Rådets status eller version har ändrats. Ladda om rådet.");
        return advice;
    }

    public async Task SaveAsync(ServiceAdvice advice, CurrentUser user, string eventType, CancellationToken ct)
    {
        advice.Version = Guid.NewGuid();
        store.Add(new AdviceEvent
        {
            Id = Guid.NewGuid(),
            ServiceAdviceId = advice.Id,
            ActorId = user.Id,
            EventType = eventType,
            OccurredAtUtc = Now
        });
        // EF Core saves state, report and event together, with an optimistic version check.
        await store.SaveAsync(ct);
    }
}

public sealed record AdviceResult(Guid Id, Guid Version);
