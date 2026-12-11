using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands;

public sealed record LoginCommand(string? UserName, string? Password) : ICommand<LoginResult>;
