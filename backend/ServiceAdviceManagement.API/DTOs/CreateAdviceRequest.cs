namespace ServiceAdviceManagement.API.DTOs;

public sealed record CreateAdviceRequest(Guid EngineId, string? Title, string? Type,
    string? Priority, DateOnly? DueDate, string? Instruction);
