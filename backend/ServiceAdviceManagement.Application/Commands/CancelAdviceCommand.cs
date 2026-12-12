using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands;

public sealed record CancelAdviceCommand(Guid Id, Guid Version, CurrentUser User) : ICommand<AdviceResult>;
