using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Technician)]
[Route("api/advice/{id:guid}/start")]
public sealed class StartAdviceController(ICommandHandler<StartAdviceCommand, AdviceResult> handler) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AdviceResult>> Start(Guid id, VersionRequest request, CancellationToken ct) =>
        Ok(await handler.Handle(new StartAdviceCommand(id, request.Version, CurrentUserResolver.Get(User)), ct));
}
