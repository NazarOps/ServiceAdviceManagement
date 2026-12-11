using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Commands;

public sealed record ReportAdviceCommand(Guid Id, Guid Version, CurrentUser User,
    string? InspectionOutcome, string? ResolutionOutcome, string? Findings,
    string? ActionsTaken, int? WorkDurationMinutes, string? Explanation) : ICommand<AdviceResult>;
