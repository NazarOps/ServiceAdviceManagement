using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Queries;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Analyst)]
[Route("api/metrics")]
public sealed class MetricsController(IQueryHandler<GetMetricsQuery, MetricsDto> handler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MetricsDto>> Get(CancellationToken ct) =>
        Ok(await handler.Handle(new GetMetricsQuery(CurrentUserResolver.Get(User)), ct));
}
