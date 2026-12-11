using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands.Handlers;

public sealed class ReassignAdviceCommandHandler(IStore store, AdviceWriter writer)
    : ICommandHandler<ReassignAdviceCommand, AdviceResult>
{
    public async Task<AdviceResult> Handle(ReassignAdviceCommand command, CancellationToken ct)
    {
        var advice = writer.Require(command.Id, command.User, Roles.Manager, command.Version, "Assigned");
        var technician = store.Users.SingleOrDefault(x => x.Id == command.TechnicianId && x.IsActive &&
            x.Role == Roles.Technician && x.DealershipId == command.User.DealershipId);
        if (technician is null || technician.Id == advice.AssignedTechnicianId)
            throw new RequestException(400, "Välj en annan aktiv tekniker hos din återförsäljare.");
        advice.AssignedTechnicianId = technician.Id;
        advice.AssignedAtUtc = writer.Now;
        await writer.SaveAsync(advice, command.User, "Reassigned", ct);
        return new AdviceResult(advice.Id, advice.Version);
    }
}
