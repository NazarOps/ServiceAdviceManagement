using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands;

public sealed record ReassignAdviceCommand(Guid Id, Guid TechnicianId, Guid Version, CurrentUser User) : ICommand<AdviceResult>;
