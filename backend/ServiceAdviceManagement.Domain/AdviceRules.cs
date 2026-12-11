namespace ServiceAdviceManagement.Domain;

public static class AdviceRules
{
    // D15: deadlines count from Sent, never from assignment, start or closure.
    public static readonly IReadOnlyDictionary<string, int> DeadlineDays =
        new Dictionary<string, int> { ["Low"] = 14, ["Medium"] = 7, ["High"] = 3 };

    public static Dictionary<string, string[]> Validate(string? title, string? type, string? priority,
        DateOnly? dueDate, string? instruction, DateOnly sentDate)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 120)
            errors["title"] = ["Rubriken ska innehålla 1–120 tecken."];
        if (string.IsNullOrWhiteSpace(instruction) || instruction.Trim().Length > 2000)
            errors["instruction"] = ["Beskrivningen ska innehålla 1–2000 tecken."];
        if (type is not ("Inspection" or "Replacement" or "Adjustment"))
            errors["type"] = ["Välj Kontroll, Byte eller Justering."];
        if (priority is null || !DeadlineDays.ContainsKey(priority))
            errors["priority"] = ["Välj Låg, Medel eller Hög prioritet."];
        if (dueDate is null || dueDate < sentDate ||
            (priority is not null && DeadlineDays.TryGetValue(priority, out var days) && dueDate > sentDate.AddDays(days)))
            errors["dueDate"] = ["Välj ett datum från skickat datum till och med prioritetsgränsen 14/7/3 kalenderdagar."];
        return errors;
    }
}
