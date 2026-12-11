using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Queries;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize]
[Route("api/advice/{id:guid}/events")]
public sealed class AdviceEventsController(IQueryHandler<GetAdviceEventsQuery, IReadOnlyList<AdviceEventDto>> handler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdviceEventDto>>> Get(Guid id, CancellationToken ct) =>
        Ok(await handler.Handle(new GetAdviceEventsQuery(id, CurrentUserResolver.Get(User)), ct));
}
