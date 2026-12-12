using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands;

public sealed record CreateAdviceCommand(Guid EngineId, string? Title, string? Type,
    string? Priority, DateOnly? DueDate, string? Instruction, CurrentUser User) : ICommand<AdviceResult>;
