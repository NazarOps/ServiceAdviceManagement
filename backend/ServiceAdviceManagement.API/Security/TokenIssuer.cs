using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.API;

public sealed class TokenIssuer(SecurityKey key) : ITokenIssuer
{
    public const string Issuer = "ServiceAdviceManagement";
    public const string Audience = "ServiceAdviceManagement.React";
    public LoginResult Issue(User user)
    {
        var expires = DateTime.UtcNow.AddMinutes(15);
        var jwt = new JwtSecurityToken(Issuer, Audience,
            [new Claim("sub", user.Id.ToString()), new Claim("jti", Guid.NewGuid().ToString())],
            DateTime.UtcNow, expires, new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new LoginResult(new JwtSecurityTokenHandler().WriteToken(jwt), expires,
            new CurrentUser(user.Id, user.UserName, user.Role, user.DealershipId));
    }
}
