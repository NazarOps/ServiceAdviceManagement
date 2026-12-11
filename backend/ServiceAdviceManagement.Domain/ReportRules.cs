namespace ServiceAdviceManagement.Domain;

public static class ReportRules
{
    public static Dictionary<string, string[]> Validate(string? inspection, string? resolution,
        string? findings, string? actions, string? explanation, int? workDurationMinutes)
    {
        var errors = new Dictionary<string, string[]>();
        if (inspection is not ("Confirmed" or "NotConfirmed" or "Inconclusive" or "UnableToPerform"))
            errors["inspectionOutcome"] = ["Välj ett giltigt kontrollutfall."];
        if (resolution is not ("Resolved" or "PartiallyResolved" or "UnableToResolve" or "NotRequired" or "NotPerformed"))
            errors["resolutionOutcome"] = ["Välj ett giltigt åtgärdsresultat."];
        if (string.IsNullOrWhiteSpace(findings) || findings.Trim().Length > 2000)
            errors["findings"] = ["Beskriv fynden med 1–2000 tecken."];
        if (string.IsNullOrWhiteSpace(actions) || actions.Trim().Length > 2000)
            errors["actionsTaken"] = ["Beskriv genomförda eller uteblivna åtgärder med 1–2000 tecken."];
        var requiresExplanation = inspection is "Inconclusive" or "UnableToPerform" ||
            resolution is "PartiallyResolved" or "UnableToResolve" or "NotPerformed";
        if ((requiresExplanation && string.IsNullOrWhiteSpace(explanation)) || explanation?.Trim().Length > 2000)
            errors["explanation"] = ["Förklara varför kontroll eller åtgärd inte kunde slutföras, högst 2000 tecken."];
        if (workDurationMinutes is null) errors["workDurationMinutes"] = ["Ange faktisk arbetstid som heltal i minuter."];
        // The preliminary outcome-combination matrix (O12) is deliberately not a final rule here.
        return errors;
    }
}
