using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;
using ServiceAdviceManagement.API.DTOs;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Analyst)]
[Route("api/advice")]
public sealed class CreateAdviceController(ICommandHandler<CreateAdviceCommand, AdviceResult> handler) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateAdviceRequest request, CancellationToken ct)
    {
        var command = new CreateAdviceCommand(request.EngineId, request.Title, request.Type, request.Priority,
            request.DueDate, request.Instruction, CurrentUserResolver.Get(User));
        var result = await handler.Handle(command, ct);
        return Created($"/api/advice/{result.Id}", result);
    }
}
