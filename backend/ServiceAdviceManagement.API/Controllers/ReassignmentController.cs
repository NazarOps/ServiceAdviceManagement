using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.API.DTOs;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Manager)]
[Route("api/advice/{id:guid}/reassignment")]
public sealed class ReassignmentController(ICommandHandler<ReassignAdviceCommand, AdviceResult> handler) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AdviceResult>> Reassign(Guid id, AssignmentRequest request, CancellationToken ct) =>
        Ok(await handler.Handle(new ReassignAdviceCommand(id, request.TechnicianId, request.Version, CurrentUserResolver.Get(User)), ct));
}
