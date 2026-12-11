namespace ServiceAdviceManagement.API.DTOs;

public sealed record ReportRequest(Guid Version, string? InspectionOutcome, string? ResolutionOutcome,
    string? Findings, string? ActionsTaken, int? WorkDurationMinutes, string? Explanation);
