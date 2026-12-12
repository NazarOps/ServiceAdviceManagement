using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;
using ServiceAdviceManagement.Application.Queries;

namespace ServiceAdviceManagement.API;

public sealed record LoginRequest(string? UserName, string? Password);

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ICommandHandler<LoginCommand, LoginResult> loginHandler,
    IQueryHandler<GetCurrentUserQuery, CurrentUser> currentUserHandler) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResult>> Login(LoginRequest request, CancellationToken ct) =>
        Ok(await loginHandler.Handle(new LoginCommand(request.UserName, request.Password), ct));

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<CurrentUser>> Me(CancellationToken ct) =>
        Ok(await currentUserHandler.Handle(new GetCurrentUserQuery(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)), ct));
}
