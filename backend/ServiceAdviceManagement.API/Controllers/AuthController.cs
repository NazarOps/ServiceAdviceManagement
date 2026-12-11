using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.API;

public sealed class TokenIssuer(SecurityKey key)
{
    public const string Issuer = "ServiceAdviceManagement";
    public const string Audience = "ServiceAdviceManagement.React";
    public object Issue(User user)
    {
        var expires = DateTime.UtcNow.AddMinutes(15);
        var jwt = new JwtSecurityToken(Issuer, Audience,
            [new Claim("sub", user.Id.ToString()), new Claim("jti", Guid.NewGuid().ToString())],
            DateTime.UtcNow, expires, new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new { accessToken = new JwtSecurityTokenHandler().WriteToken(jwt), expiresAtUtc = expires,
            user = new CurrentUser(user.Id, user.UserName, user.Role, user.DealershipId) };
    }
}

public sealed record LoginRequest(string? UserName, string? Password);

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IStore store, TokenIssuer issuer) : ControllerBase
{
    private static readonly PasswordHasher<User> Hasher = new();
    private static readonly User Dummy = new();
    private static readonly string DummyHash = Hasher.HashPassword(Dummy, Guid.NewGuid().ToString());

    [HttpPost("login")]
    [AllowAnonymous]
    public IActionResult Login(LoginRequest request)
    {
            if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Length > 120 ||
                string.IsNullOrEmpty(request.Password) || request.Password.Length > 256)
                return Problem(statusCode: 401, title: "Felaktiga inloggningsuppgifter.");
            var user = store.Users.SingleOrDefault(x => x.UserName == request.UserName.Trim().ToLowerInvariant());
            var result = Hasher.VerifyHashedPassword(user ?? Dummy, user?.PasswordHash ?? DummyHash, request.Password);
            if (user is null || !user.IsActive || result == PasswordVerificationResult.Failed)
                return Problem(statusCode: 401, title: "Felaktiga inloggningsuppgifter.");
            return Ok(issuer.Issue(user));
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<CurrentUser> Me() => Ok(GetUser(User, store));

    public static CurrentUser GetUser(ClaimsPrincipal principal, IStore store)
    {
        var id = Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = store.Users.Single(x => x.Id == id && x.IsActive);
        return new CurrentUser(user.Id, user.UserName, user.Role, user.DealershipId);
    }
}
