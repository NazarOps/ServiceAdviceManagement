using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Queries;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize]
[Route("api/advice/{id:guid}/report")]
public sealed class ReportsController(IQueryHandler<GetReportQuery, ServiceReportDto> handler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ServiceReportDto>> Get(Guid id, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReportQuery(id, CurrentUserResolver.Get(User)), ct));
}
