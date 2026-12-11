using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Queries;
using ServiceAdviceManagement.Application.Commands;
using ServiceAdviceManagement.API.DTOs;

namespace ServiceAdviceManagement.API.Controllers;

[ApiController, Authorize]
[Route("api/advice")]
public sealed class AdviceController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Page<AdviceDto>>> List(
        [FromServices] IQueryHandler<ListAdviceQuery, Page<AdviceDto>> handler,
        CancellationToken ct, int page = 1, int pageSize = 20, string? status = null) =>
        Ok(await handler.Handle(new ListAdviceQuery(CurrentUserResolver.Get(User), page, pageSize, status), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AdviceDto>> Detail(Guid id,
        [FromServices] IQueryHandler<GetAdviceQuery, AdviceDto> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetAdviceQuery(id, CurrentUserResolver.Get(User)), ct));

    [HttpPost, Authorize(Roles = Roles.Analyst)]
    public async Task<ActionResult<AdviceResult>> Create(CreateAdviceRequest request,
        [FromServices] ICommandHandler<CreateAdviceCommand, AdviceResult> handler, CancellationToken ct)
    {
        var command = new CreateAdviceCommand(request.EngineId, request.Title, request.Type, request.Priority,
            request.DueDate, request.Instruction, CurrentUserResolver.Get(User));
        var result = await handler.Handle(command, ct);
        return Created($"/api/advice/{result.Id}", result);
    }

    [HttpPost("{id:guid}/assignment"), Authorize(Roles = Roles.Manager)]
    public async Task<ActionResult<AdviceResult>> Assign(Guid id, AssignmentRequest request,
        [FromServices] ICommandHandler<AssignAdviceCommand, AdviceResult> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new AssignAdviceCommand(id, request.TechnicianId, request.Version, CurrentUserResolver.Get(User)), ct));

    [HttpPost("{id:guid}/reassignment"), Authorize(Roles = Roles.Manager)]
    public async Task<ActionResult<AdviceResult>> Reassign(Guid id, AssignmentRequest request,
        [FromServices] ICommandHandler<ReassignAdviceCommand, AdviceResult> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new ReassignAdviceCommand(id, request.TechnicianId, request.Version, CurrentUserResolver.Get(User)), ct));

    [HttpPost("{id:guid}/start"), Authorize(Roles = Roles.Technician)]
    public async Task<ActionResult<AdviceResult>> Start(Guid id, VersionRequest request,
        [FromServices] ICommandHandler<StartAdviceCommand, AdviceResult> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new StartAdviceCommand(id, request.Version, CurrentUserResolver.Get(User)), ct));

    [HttpPost("{id:guid}/report"), Authorize(Roles = Roles.Technician)]
    public async Task<ActionResult<AdviceResult>> Report(Guid id, ReportRequest request,
        [FromServices] ICommandHandler<ReportAdviceCommand, AdviceResult> handler, CancellationToken ct)
    {
        var command = new ReportAdviceCommand(id, request.Version, CurrentUserResolver.Get(User),
            request.InspectionOutcome, request.ResolutionOutcome, request.Findings, request.ActionsTaken,
            request.WorkDurationMinutes, request.Explanation);
        return Created($"/api/advice/{id}/report", await handler.Handle(command, ct));
    }

    [HttpGet("{id:guid}/report")]
    public async Task<ActionResult<ServiceReportDto>> GetReport(Guid id,
        [FromServices] IQueryHandler<GetReportQuery, ServiceReportDto> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReportQuery(id, CurrentUserResolver.Get(User)), ct));

    [HttpGet("{id:guid}/events")]
    public async Task<ActionResult<IReadOnlyList<AdviceEventDto>>> Events(Guid id,
        [FromServices] IQueryHandler<GetAdviceEventsQuery, IReadOnlyList<AdviceEventDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetAdviceEventsQuery(id, CurrentUserResolver.Get(User)), ct));

    [HttpPost("{id:guid}/close"), Authorize(Roles = Roles.Analyst)]
    public async Task<ActionResult<AdviceResult>> Close(Guid id, CloseAdviceRequest request,
        [FromServices] ICommandHandler<CloseAdviceCommand, AdviceResult> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new CloseAdviceCommand(id, request.Version, request.ReportRead, CurrentUserResolver.Get(User)), ct));

    [HttpPost("{id:guid}/cancel"), Authorize(Roles = Roles.Analyst)]
    public async Task<ActionResult<AdviceResult>> Cancel(Guid id, VersionRequest request,
        [FromServices] ICommandHandler<CancelAdviceCommand, AdviceResult> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new CancelAdviceCommand(id, request.Version, CurrentUserResolver.Get(User)), ct));
}
