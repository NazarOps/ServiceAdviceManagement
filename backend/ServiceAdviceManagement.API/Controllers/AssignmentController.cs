using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.API.DTOs;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Manager)]
[Route("api/advice/{id:guid}/assignment")]
public sealed class AssignmentController(ICommandHandler<AssignAdviceCommand, AdviceResult> handler) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AdviceResult>> Assign(Guid id, AssignmentRequest request, CancellationToken ct) =>
        Ok(await handler.Handle(new AssignAdviceCommand(id, request.TechnicianId, request.Version, CurrentUserResolver.Get(User)), ct));
}
