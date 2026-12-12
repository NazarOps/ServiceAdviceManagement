namespace ServiceAdviceManagement.Application.DTOs;

public sealed record Page<T>(IReadOnlyList<T> Items, int Total, int PageNumber, int PageSize);

public sealed class AdviceDto
{
    public Guid Id { get; init; }
    public Guid Version { get; init; }
    public string Title { get; init; } = "";
    public string Instruction { get; init; } = "";
    public string Type { get; init; } = "";
    public string Priority { get; init; } = "";
    public string Status { get; init; } = "";
    public DateOnly DueDate { get; init; }
    public bool? IsOverdue { get; init; }
    public EngineDto Engine { get; init; } = null!;
    public Guid AnalystId { get; init; }
    public string AnalystName { get; init; } = "";
    public Guid? AssignedTechnicianId { get; init; }
    public string? AssignedTechnicianName { get; init; }
    public Guid? ClosedById { get; init; }
    public string? ClosedByName { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? AssignedAtUtc { get; init; }
    public DateTime? StartedAtUtc { get; init; }
    public DateTime? ReportedAtUtc { get; init; }
    public DateTime? ClosedAtUtc { get; init; }
    public DateTime? CancelledAtUtc { get; init; }
}
