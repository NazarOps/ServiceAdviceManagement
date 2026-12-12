export const labels = {
  Analyst: 'Analytiker',
  DealerManager: 'Återförsäljarchef',
  Technician: 'Tekniker',
  Sent: 'Skickat',
  Assigned: 'Tilldelat',
  InProgress: 'Pågående',
  Reported: 'Rapporterat',
  Closed: 'Avslutat',
  Cancelled: 'Återkallat',
  Low: 'Låg',
  Medium: 'Medel',
  High: 'Hög',
  Inspection: 'Kontroll',
  Replacement: 'Byte',
  Adjustment: 'Justering',
  Confirmed: 'Bekräftad avvikelse',
  NotConfirmed: 'Ingen avvikelse',
  Inconclusive: 'Kan inte bedömas',
  UnableToPerform: 'Kunde inte utföra',
  Resolved: 'Åtgärdat',
  PartiallyResolved: 'Delvis åtgärdat',
  UnableToResolve: 'Kunde inte åtgärda',
  NotRequired: 'Åtgärd behövdes inte',
  NotPerformed: 'Ingen åtgärd utförd',
  Created: 'Skapat',
  Reassigned: 'Omtilldelat',
  Started: 'Påbörjat',
};
export const label = (value) => labels[value] || value;
export const date = (value) =>
  value
    ? /^\d{4}-\d{2}-\d{2}$/.test(value)
      ? value
      : new Date(value).toLocaleDateString('sv-SE')
    : '—';
export const timestamp = (value) =>
  value ? new Date(value).toLocaleString('sv-SE') : '—';
