using ServiceAdviceManagement.Domain;
using Xunit;

namespace ServiceAdviceManagement.UnitTests;

public sealed class MetricsRulesTests
{
    [Theory, Trait("Krav", "AK-3.3.2")]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(-1, 2)]
    [InlineData(3, 2)]
    public void Invalid_denominator_or_counts_are_not_measurable(int numerator, int denominator) =>
        Assert.Null(MetricsRules.Percentage(numerator, denominator));

    [Theory, Trait("Krav", "AK-3.3.1")]
    [InlineData(0, 2, 0)]
    [InlineData(1, 2, 50)]
    [InlineData(3, 3, 100)]
    public void Valid_counts_produce_percentage(int numerator, int denominator, int expected) =>
        Assert.Equal(expected, MetricsRules.Percentage(numerator, denominator));
}
