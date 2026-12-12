using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Application.Abstractions;

public interface IPasswordVerifier
{
    bool Verify(User? user, string password);
}
public interface ITokenIssuer
{
    LoginResult Issue(User user);
}
public sealed record LoginResult(string AccessToken, DateTime ExpiresAtUtc, CurrentUser User);
