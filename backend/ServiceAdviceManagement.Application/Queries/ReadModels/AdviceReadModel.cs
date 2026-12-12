using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Application.Queries.ReadModels;

public sealed class AdviceReadModel(IStore store, AdviceAccess access, BusinessRules rules, TimeProvider time)
{
    public Page<AdviceDto> List(CurrentUser user, int page = 1, int pageSize = 20, string? status = null)
    {
        if (page < 1 || page > 100000 || pageSize < 1 || pageSize > 100)
            throw new RequestException(400, "Ogiltig sidindelning.");
        var query = access.Visible(user);
        if (!string.IsNullOrEmpty(status))
        {
            if (status is not ("Sent" or "Assigned" or "InProgress" or "Reported" or "Closed" or "Cancelled"))
                throw new RequestException(400, "Okänd status.");
            query = query.Where(x => x.Status == status);
        }
        var total = query.Count();
        var items = query.OrderByDescending(x => x.CreatedAtUtc).ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToList().Select(Map).ToList();
        return new Page<AdviceDto>(items, total, page, pageSize);
    }

    public AdviceDto Detail(Guid id, CurrentUser user) => Map(access.Find(id, user));

    private AdviceDto Map(ServiceAdvice advice)
    {
        var engine = store.Engines.Single(x => x.Id == advice.EngineId);
        var dealer = store.Dealerships.Single(x => x.Id == advice.DealershipId);
        string? UserName(Guid? id) => id is null ? null : store.Users.Where(x => x.Id == id).Select(x => x.UserName).Single();
        return new AdviceDto
        {
            Id = advice.Id,
            Version = advice.Version,
            Title = advice.Title,
            Instruction = advice.Instruction,
            Type = advice.Type,
            Priority = advice.Priority,
            Status = advice.Status,
            DueDate = DateOnly.FromDateTime(advice.DueDate),
            AnalystId = advice.AnalystId,
            IsOverdue = string.IsNullOrWhiteSpace(rules.CalendarTimeZoneId) ? null : advice.Status != "Cancelled" &&
                rules.BusinessDate(advice.ReportedAtUtc ?? time.GetUtcNow().UtcDateTime) > DateOnly.FromDateTime(advice.DueDate),
            AnalystName = UserName(advice.AnalystId)!,
            AssignedTechnicianId = advice.AssignedTechnicianId,
            AssignedTechnicianName = UserName(advice.AssignedTechnicianId),
            ClosedById = advice.ClosedById,
            ClosedByName = UserName(advice.ClosedById),
            CreatedAtUtc = advice.CreatedAtUtc,
            AssignedAtUtc = advice.AssignedAtUtc,
            StartedAtUtc = advice.StartedAtUtc,
            ReportedAtUtc = advice.ReportedAtUtc,
            ClosedAtUtc = advice.ClosedAtUtc,
            CancelledAtUtc = advice.CancelledAtUtc,
            Engine = new EngineDto(engine.Id, engine.SerialNumber, engine.Model, engine.OperationalHours,
                advice.DealershipId, dealer.Name)
        };
    }
}
