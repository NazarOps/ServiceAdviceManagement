using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries;

public sealed record MetricDto(int Numerator, int Denominator, decimal? Percentage);
public sealed record MetricsDto(bool IsConfigured, string Scope, string? Note, MetricDto? ResponseRate,
    MetricDto? Accuracy, decimal ResponseTarget, int TotalAdvice);
public sealed record GetMetricsQuery(CurrentUser User) : IQuery<MetricsDto>;
