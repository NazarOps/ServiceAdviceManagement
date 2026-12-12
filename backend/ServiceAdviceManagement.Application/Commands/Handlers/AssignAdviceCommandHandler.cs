using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands.Handlers;

public sealed class AssignAdviceCommandHandler(IStore store, AdviceWriter writer)
    : ICommandHandler<AssignAdviceCommand, AdviceResult>
{
    public async Task<AdviceResult> Handle(AssignAdviceCommand command, CancellationToken ct)
    {
        var advice = writer.Require(command.Id, command.User, Roles.Manager, command.Version, "Sent");
        var technician = store.Users.SingleOrDefault(x => x.Id == command.TechnicianId && x.IsActive &&
            x.Role == Roles.Technician && x.DealershipId == command.User.DealershipId);
        if (technician is null) throw new RequestException(400, "Välj en aktiv tekniker hos din återförsäljare.");
        advice.AssignedTechnicianId = technician.Id;
        advice.AssignedAtUtc = writer.Now;
        advice.Status = "Assigned";
        await writer.SaveAsync(advice, command.User, "Assigned", ct);
        return new AdviceResult(advice.Id, advice.Version);
    }
}
