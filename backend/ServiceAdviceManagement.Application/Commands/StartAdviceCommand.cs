using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands;

public sealed record StartAdviceCommand(Guid Id, Guid Version, CurrentUser User) : ICommand<AdviceResult>;
