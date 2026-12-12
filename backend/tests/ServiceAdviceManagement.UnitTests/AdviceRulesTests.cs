using ServiceAdviceManagement.Domain;
using Xunit;

namespace ServiceAdviceManagement.UnitTests;

public sealed class AdviceRulesTests
{
    private static readonly DateOnly Sent = new(2026, 12, 11);
    [Theory, Trait("Krav", "AK-1.4.3")]
    [InlineData("Low", 14)]
    [InlineData("Medium", 7)]
    [InlineData("High", 3)]
    public void Maximum_deadline_is_inclusive(string priority, int days) =>
        Assert.Empty(AdviceRules.Validate("Kontrollera kylning", "Inspection", priority, Sent.AddDays(days), "Påhittad kontrollinstruktion.", Sent));

    [Theory, Trait("Krav", "AK-1.4.3")]
    [InlineData("Low", 15)]
    [InlineData("Medium", 8)]
    [InlineData("High", 4)]
    public void Deadline_beyond_limit_is_rejected(string priority, int days) =>
        Assert.Contains("dueDate", AdviceRules.Validate("Kontroll", "Inspection", priority, Sent.AddDays(days), "Instruktion", Sent).Keys);

    [Fact, Trait("Krav", "AK-1.2.2")]
    public void Blank_title_is_rejected() => Assert.Contains("title", AdviceRules.Validate("  ", "Inspection", "High", Sent, "Kontroll", Sent).Keys);
    [Fact, Trait("Krav", "AK-1.2.2")]
    public void Long_title_is_rejected() => Assert.Contains("title", AdviceRules.Validate(new string('x', 121), "Inspection", "High", Sent, "Kontroll", Sent).Keys);
    [Fact, Trait("Krav", "AK-1.2.2")]
    public void Blank_instruction_is_rejected() => Assert.Contains("instruction", AdviceRules.Validate("Kontroll", "Inspection", "High", Sent, "  ", Sent).Keys);
    [Fact, Trait("Krav", "AK-1.4.2")]
    public void Unknown_priority_is_rejected() => Assert.Contains("priority", AdviceRules.Validate("Kontroll", "Inspection", "Urgent", Sent, "Instruktion", Sent).Keys);
    [Fact, Trait("Krav", "AK-1.4.2")]
    public void Missing_date_is_rejected() => Assert.Contains("dueDate", AdviceRules.Validate("Kontroll", "Inspection", "High", null, "Instruktion", Sent).Keys);
    [Fact, Trait("Krav", "AK-1.4.2")]
    public void Past_date_is_rejected() => Assert.Contains("dueDate", AdviceRules.Validate("Kontroll", "Inspection", "High", Sent.AddDays(-1), "Instruktion", Sent).Keys);
    [Theory, Trait("Krav", "AK-1.2.1")]
    [InlineData("Inspection")]
    [InlineData("Replacement")]
    [InlineData("Adjustment")]
    public void All_three_types_are_supported(string type) => Assert.Empty(AdviceRules.Validate("Kontroll", type, "High", Sent, "Instruktion", Sent));
}
