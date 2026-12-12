using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Domain;
using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Application.Commands.Handlers;

public sealed class ReportAdviceCommandHandler(IStore store, AdviceWriter writer, BusinessRules rules)
    : ICommandHandler<ReportAdviceCommand, AdviceResult>
{
    public async Task<AdviceResult> Handle(ReportAdviceCommand command, CancellationToken ct)
    {
        var advice = writer.Require(command.Id, command.User, Roles.Technician, command.Version, "InProgress");
        if (advice.AssignedTechnicianId != command.User.Id)
            throw new RequestException(403, "Endast tilldelad tekniker får rapportera i första versionen.");
        if (store.Reports.Any(x => x.ServiceAdviceId == advice.Id))
            throw new RequestException(409, "En rapport finns redan. Originalet bevaras.");
        var errors = ReportRules.Validate(command.InspectionOutcome, command.ResolutionOutcome,
            command.Findings, command.ActionsTaken, command.Explanation, command.WorkDurationMinutes);
        if (rules.MinimumWorkDurationMinutes is null)
            throw new RequestException(503, "Arbetstidens lägsta tillåtna värde behöver fastställas och konfigureras (O15).");
        if (command.WorkDurationMinutes < rules.MinimumWorkDurationMinutes)
            errors["workDurationMinutes"] = [$"Arbetstiden ska vara minst {rules.MinimumWorkDurationMinutes} minuter."];
        if (errors.Count > 0) throw new RequestException(400, "Kontrollera rapportens uppgifter.", errors);
        var now = writer.Now;
        store.Add(new ServiceReport
        {
            Id = Guid.NewGuid(),
            ServiceAdviceId = advice.Id,
            ReportedById = command.User.Id,
            InspectionOutcome = command.InspectionOutcome!,
            ResolutionOutcome = command.ResolutionOutcome!,
            Findings = command.Findings!.Trim(),
            ActionsTaken = command.ActionsTaken!.Trim(),
            Explanation = command.Explanation?.Trim() ?? "",
            WorkDurationMinutes = command.WorkDurationMinutes!.Value,
            ReportedAtUtc = now
        });
        advice.Status = "Reported";
        advice.ReportedAtUtc = now;
        await writer.SaveAsync(advice, command.User, "Reported", ct);
        return new AdviceResult(advice.Id, advice.Version);
    }
}
