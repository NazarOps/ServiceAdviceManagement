using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Application;

public sealed class AdviceAccess(IStore store, BusinessRules rules)
{
    public IQueryable<ServiceAdvice> Visible(CurrentUser user) => user.Role switch
    {
        Roles.Analyst => store.Advice,
        Roles.Manager => store.Advice.Where(x => x.DealershipId == user.DealershipId),
        Roles.Technician => store.Advice.Where(x => x.DealershipId == user.DealershipId &&
            (x.AssignedTechnicianId == user.Id || rules.TechnicianOpenStatuses.Contains(x.Status))),
        _ => store.Advice.Where(x => false)
    };

    public ServiceAdvice Find(Guid id, CurrentUser user) => Visible(user).SingleOrDefault(x => x.Id == id)
        ?? throw new RequestException(404, "Servicerådet kunde inte hittas.");

    public static void RequireRole(CurrentUser user, string role)
    {
        if (user.Role != role) throw new RequestException(403, "Din roll får inte utföra åtgärden.");
    }
}
