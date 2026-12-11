namespace ServiceAdviceManagement.Domain;

public static class AdviceRules
{
    // D15: deadlines count from Sent, never from assignment, start or closure.
    public static readonly IReadOnlyDictionary<string, int> DeadlineDays =
        new Dictionary<string, int> { ["Low"] = 14, ["Medium"] = 7, ["High"] = 3 };

    public static Dictionary<string, string[]> Validate(string? title, string? type, string? priority,
        DateOnly? dueDate, string? instruction, DateOnly sentDate)
    {
        // Implemented in the next test-driven step.
        return [];
    }
}
