using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands.Handlers;

public sealed class StartAdviceCommandHandler(AdviceWriter writer) : ICommandHandler<StartAdviceCommand, AdviceResult>
{
    public async Task<AdviceResult> Handle(StartAdviceCommand command, CancellationToken ct)
    {
        var advice = writer.Require(command.Id, command.User, Roles.Technician, command.Version, "Assigned");
        if (advice.AssignedTechnicianId != command.User.Id)
            throw new RequestException(403, "Endast tilldelad tekniker får påbörja rådet.");
        advice.Status = "InProgress";
        advice.StartedAtUtc = writer.Now;
        await writer.SaveAsync(advice, command.User, "Started", ct);
        return new AdviceResult(advice.Id, advice.Version);
    }
}
