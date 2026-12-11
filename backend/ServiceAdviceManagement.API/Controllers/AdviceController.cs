using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Queries;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize]
[Route("api/advice")]
public sealed class AdviceController(IQueryHandler<ListAdviceQuery, Page<AdviceDto>> listHandler,
    IQueryHandler<GetAdviceQuery, AdviceDto> detailHandler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Page<AdviceDto>>> List(CancellationToken ct, int page = 1, int pageSize = 20, string? status = null) =>
        Ok(await listHandler.Handle(new ListAdviceQuery(CurrentUserResolver.Get(User), page, pageSize, status), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AdviceDto>> Detail(Guid id, CancellationToken ct) =>
        Ok(await detailHandler.Handle(new GetAdviceQuery(id, CurrentUserResolver.Get(User)), ct));
}
