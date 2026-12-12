using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries.Handlers;

public sealed class ListTechniciansQueryHandler(IStore store) : IQueryHandler<ListTechniciansQuery, IReadOnlyList<TechnicianDto>>
{
    public Task<IReadOnlyList<TechnicianDto>> Handle(ListTechniciansQuery query, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        AdviceAccess.RequireRole(query.User, Roles.Manager);
        IReadOnlyList<TechnicianDto> result = store.Users.Where(x => x.IsActive && x.Role == Roles.Technician &&
            x.DealershipId == query.User.DealershipId).OrderBy(x => x.UserName)
            .Select(x => new TechnicianDto(x.Id, x.UserName)).ToList();
        return Task.FromResult(result);
    }
}
