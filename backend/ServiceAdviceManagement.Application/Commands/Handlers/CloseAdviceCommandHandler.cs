using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands.Handlers;

public sealed class CloseAdviceCommandHandler(IStore store, AdviceWriter writer) : ICommandHandler<CloseAdviceCommand, AdviceResult>
{
    public async Task<AdviceResult> Handle(CloseAdviceCommand command, CancellationToken ct)
    {
        var advice = writer.Require(command.Id, command.User, Roles.Analyst, command.Version, "Reported");
        if (!command.ReportRead) throw new RequestException(400, "Bekräfta att du har läst återrapporten.");
        if (!store.Reports.Any(x => x.ServiceAdviceId == advice.Id)) throw new RequestException(409, "Rapport saknas.");
        advice.Status = "Closed";
        advice.ClosedById = command.User.Id;
        advice.ClosedAtUtc = writer.Now;
        await writer.SaveAsync(advice, command.User, "Closed", ct);
        return new AdviceResult(advice.Id, advice.Version);
    }
}
