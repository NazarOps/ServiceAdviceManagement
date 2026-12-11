using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;

namespace ServiceAdviceManagement.API.Controllers;

public sealed record CloseAdviceRequest(Guid Version, bool ReportRead);

[ApiController, Authorize(Roles = Roles.Analyst)]
[Route("api/advice/{id:guid}/close")]
public sealed class CloseAdviceController(ICommandHandler<CloseAdviceCommand, AdviceResult> handler) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AdviceResult>> Close(Guid id, CloseAdviceRequest request, CancellationToken ct) =>
        Ok(await handler.Handle(new CloseAdviceCommand(id, request.Version, request.ReportRead, CurrentUserResolver.Get(User)), ct));
}
