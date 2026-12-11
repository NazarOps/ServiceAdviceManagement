using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Analyst + "," + Roles.Manager)]
[Route("api/engines")]
public sealed class EnginesController(EngineQueries queries, IStore store) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<EngineDto>> List() => Ok(queries.List(AuthController.GetUser(User, store)));
}
