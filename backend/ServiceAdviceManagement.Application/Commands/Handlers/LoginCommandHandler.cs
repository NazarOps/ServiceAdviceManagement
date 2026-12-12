using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands.Handlers;

public sealed class LoginCommandHandler(IStore store, IPasswordVerifier verifier, ITokenIssuer issuer)
    : ICommandHandler<LoginCommand, LoginResult>
{
    public Task<LoginResult> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(command.UserName) || command.UserName.Length > 120 ||
            string.IsNullOrEmpty(command.Password) || command.Password.Length > 256)
            throw new RequestException(401, "Felaktiga inloggningsuppgifter.");
        var name = command.UserName.Trim().ToLowerInvariant();
        var user = store.Users.SingleOrDefault(x => x.UserName == name);
        var valid = verifier.Verify(user, command.Password);
        if (user is null || !user.IsActive || !valid)
            throw new RequestException(401, "Felaktiga inloggningsuppgifter.");
        return Task.FromResult(issuer.Issue(user));
    }
}
