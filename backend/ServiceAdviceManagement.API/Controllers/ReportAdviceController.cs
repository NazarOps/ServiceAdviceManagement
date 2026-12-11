using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.API.DTOs;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize(Roles = Roles.Technician)]
[Route("api/advice/{id:guid}/report")]
public sealed class ReportAdviceController(ICommandHandler<ReportAdviceCommand, AdviceResult> handler) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AdviceResult>> Report(Guid id, ReportRequest request, CancellationToken ct)
    {
        var command = new ReportAdviceCommand(id, request.Version, CurrentUserResolver.Get(User),
            request.InspectionOutcome, request.ResolutionOutcome, request.Findings, request.ActionsTaken,
            request.WorkDurationMinutes, request.Explanation);
        var result = await handler.Handle(command, ct);
        return Created($"/api/advice/{id}/report", result);
    }
}
