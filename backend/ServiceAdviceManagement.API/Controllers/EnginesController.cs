using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Queries;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Analyst + "," + Roles.Manager)]
[Route("api/engines")]
public sealed class EnginesController(IQueryHandler<ListEnginesQuery, IReadOnlyList<EngineDto>> handler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EngineDto>>> List(CancellationToken ct) =>
        Ok(await handler.Handle(new ListEnginesQuery(CurrentUserResolver.Get(User)), ct));
}
