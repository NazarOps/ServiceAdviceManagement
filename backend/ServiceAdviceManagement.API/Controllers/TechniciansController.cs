using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Queries;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Manager)]
[Route("api/technicians")]
public sealed class TechniciansController(IQueryHandler<ListTechniciansQuery, IReadOnlyList<TechnicianDto>> handler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TechnicianDto>>> List(CancellationToken ct) =>
        Ok(await handler.Handle(new ListTechniciansQuery(CurrentUserResolver.Get(User)), ct));
}
