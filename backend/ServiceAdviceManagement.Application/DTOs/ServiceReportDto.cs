namespace ServiceAdviceManagement.Application.DTOs;

public sealed record ServiceReportDto(Guid Id, Guid ServiceAdviceId, Guid ReportedById, string ReportedByName,
    string InspectionOutcome, string ResolutionOutcome, string Findings, string ActionsTaken,
    int WorkDurationMinutes, string Explanation, DateTime ReportedAtUtc);
