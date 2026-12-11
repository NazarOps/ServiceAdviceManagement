using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Analyst)]
[Route("api/advice")]
public sealed class CreateAdviceController(CreateAdviceHandler handler, IStore store) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateAdviceRequest request, CancellationToken ct)
    {
        var result = await handler.Handle(request, AuthController.GetUser(User, store), ct);
        return Created($"/api/advice/{result.Id}", result);
    }
}
