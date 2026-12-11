using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands;

public sealed record CloseAdviceCommand(Guid Id, Guid Version, bool ReportRead, CurrentUser User) : ICommand<AdviceResult>;
