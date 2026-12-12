namespace ServiceAdviceManagement.Domain;

public static class MetricsRules
{
    public static decimal? Percentage(int numerator, int denominator) =>
        denominator <= 0 || numerator < 0 || numerator > denominator ? null : decimal.Round(100m * numerator / denominator, 1);
}
