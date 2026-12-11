using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize]
[Route("api/advice")]
public sealed class AdviceController(AdviceQueries queries, IStore store) : ControllerBase
{
    [HttpGet]
    public ActionResult<Page<AdviceDto>> List(int page = 1, int pageSize = 20, string? status = null) =>
        Ok(queries.List(AuthController.GetUser(User, store), page, pageSize, status));

    [HttpGet("{id:guid}")]
    public ActionResult<AdviceDto> Detail(Guid id) => Ok(queries.Detail(id, AuthController.GetUser(User, store)));
}
