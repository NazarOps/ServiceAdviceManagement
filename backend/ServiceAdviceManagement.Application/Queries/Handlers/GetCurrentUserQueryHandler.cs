using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries.Handlers;

public sealed class GetCurrentUserQueryHandler(IStore store) : IQueryHandler<GetCurrentUserQuery, CurrentUser>
{
    public Task<CurrentUser> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = store.Users.SingleOrDefault(x => x.Id == query.Id && x.IsActive)
            ?? throw new RequestException(401, "Logga in igen.");
        return Task.FromResult(new CurrentUser(user.Id, user.UserName, user.Role, user.DealershipId));
    }
}
