using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands;

public sealed record AssignAdviceCommand(Guid Id, Guid TechnicianId, Guid Version, CurrentUser User) : ICommand<AdviceResult>;
