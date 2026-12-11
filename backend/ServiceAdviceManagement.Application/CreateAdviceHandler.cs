using ServiceAdviceManagement.Domain;
using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Application;

public sealed record CreateAdviceRequest(Guid EngineId, string? Title, string? Type,
    string? Priority, DateOnly? DueDate, string? Instruction);

public sealed class CreateAdviceHandler(IStore store, AdviceWriter writer, BusinessRules rules)
{
    public async Task<AdviceResult> Handle(CreateAdviceRequest request, CurrentUser user, CancellationToken ct)
    {
        AdviceAccess.RequireRole(user, Roles.Analyst);
        var now = writer.Now;
        var errors = AdviceRules.Validate(request.Title, request.Type, request.Priority, request.DueDate,
            request.Instruction, rules.BusinessDate(now));
        var engine = store.Engines.SingleOrDefault(x => x.Id == request.EngineId);
        if (engine is null) errors["engineId"] = ["Välj en registrerad demomotor."];
        if (errors.Count > 0) throw new RequestException(400, "Kontrollera formuläret.", errors);
        var advice = new ServiceAdvice { Id = Guid.NewGuid(), EngineId = engine!.Id,
            DealershipId = engine.DealershipId, AnalystId = user.Id,
            Title = request.Title!.Trim(), Instruction = request.Instruction!.Trim(),
            Type = request.Type!, Priority = request.Priority!,
            // Existing schema stores the calendar date at UTC midnight; DTOs expose date only.
            DueDate = DateTime.SpecifyKind(request.DueDate!.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
            Status = "Sent", CreatedAtUtc = now };
        store.Add(advice);
        await writer.SaveAsync(advice, user, "Created", ct);
        return new AdviceResult(advice.Id, advice.Version);
    }
}
