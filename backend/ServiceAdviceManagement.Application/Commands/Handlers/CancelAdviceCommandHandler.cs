using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands.Handlers;

public sealed class CancelAdviceCommandHandler(AdviceWriter writer) : ICommandHandler<CancelAdviceCommand, AdviceResult>
{
    public async Task<AdviceResult> Handle(CancelAdviceCommand command, CancellationToken ct)
    {
        var advice = writer.Require(command.Id, command.User, Roles.Analyst, command.Version, "Sent");
        advice.Status = "Cancelled";
        advice.CancelledAtUtc = writer.Now;
        await writer.SaveAsync(advice, command.User, "Cancelled", ct);
        return new AdviceResult(advice.Id, advice.Version);
    }
}
