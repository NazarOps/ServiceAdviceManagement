using ServiceAdviceManagement.Domain;
using Xunit;

namespace ServiceAdviceManagement.UnitTests;

public sealed class ReportRulesTests
{
    [Theory, Trait("Krav", "AK-3.1.7")]
    [InlineData("UnableToPerform", "NotPerformed")]
    [InlineData("Inconclusive", "NotRequired")]
    [InlineData("Confirmed", "UnableToResolve")]
    [InlineData("Confirmed", "PartiallyResolved")]
    public void Incomplete_work_requires_explanation(string inspection, string resolution) =>
        Assert.Contains("explanation", ReportRules.Validate(inspection, resolution, "Fynd", "Åtgärder", " ", 12).Keys);

    [Theory, Trait("Krav", "AK-3.1.1")]
    [InlineData("Confirmed", "Resolved")]
    [InlineData("Confirmed", "UnableToResolve")]
    [InlineData("UnableToPerform", "NotPerformed")]
    public void Documented_outcomes_are_accepted(string inspection, string resolution) =>
        Assert.Empty(ReportRules.Validate(inspection, resolution, "Fynd", "Åtgärder", "Dokumenterat hinder", 23));

    [Fact, Trait("Krav", "AK-3.1.2")]
    public void Missing_duration_is_not_replaced_by_elapsed_time() =>
        Assert.Contains("workDurationMinutes", ReportRules.Validate("Confirmed", "Resolved", "Fynd", "Åtgärder", null, null).Keys);
}
