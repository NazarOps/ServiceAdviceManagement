import React, { useEffect, useState } from 'react';
import { api } from './api';
export const labels = {
  Analyst: 'Analytiker', DealerManager: 'Återförsäljarchef', Technician: 'Tekniker',
  Sent: 'Skickat', Assigned: 'Tilldelat', InProgress: 'Pågående', Reported: 'Rapporterat',
  Closed: 'Avslutat', Cancelled: 'Återkallat', Low: 'Låg', Medium: 'Medel', High: 'Hög',
  Inspection: 'Kontroll', Replacement: 'Byte', Adjustment: 'Justering',
  Confirmed: 'Bekräftad avvikelse', NotConfirmed: 'Ingen avvikelse', Inconclusive: 'Kan inte bedömas',
  UnableToPerform: 'Kunde inte utföra', Resolved: 'Åtgärdat', PartiallyResolved: 'Delvis åtgärdat',
  UnableToResolve: 'Kunde inte åtgärda', NotRequired: 'Åtgärd behövdes inte', NotPerformed: 'Ingen åtgärd utförd',
  Created: 'Skapat', Reassigned: 'Omtilldelat', Started: 'Påbörjat'
};
export const label = value => labels[value] || value;
export const date = value => value ? /^\d{4}-\d{2}-\d{2}$/.test(value) ? value : new Date(value).toLocaleDateString('sv-SE') : '—';
export const timestamp = value => value ? new Date(value).toLocaleString('sv-SE') : '—';
export function Badge({ value }) { return <span className={`badge ${value}`}>{label(value)}</span>; }
export function ErrorBox({ error, retry }) {
  return <div className="error" role="alert"><strong>{error.message}</strong>
    {error.errors && <ul>{Object.entries(error.errors).flatMap(([field, messages]) => messages.map(message => <li key={`${field}-${message}`}>{message}</li>))}</ul>}
    {retry && <button className="secondary" onClick={retry}>Försök igen</button>}</div>;
}
export function useApi(path, revision = 0) {
  const [state, setState] = useState({ loading: true, data: null, error: null });
  const [attempt, setAttempt] = useState(0);
  useEffect(() => {
    const controller = new AbortController();
    setState({ loading: true, data: null, error: null });
    api(path, { signal: controller.signal }).then(data => { if (!controller.signal.aborted) setState({ data, loading: false, error: null }); })
      .catch(error => { if (!controller.signal.aborted) setState({ data: null, loading: false, error }); });
    return () => controller.abort();
  }, [path, revision, attempt]);
  return { ...state, retry: () => setAttempt(value => value + 1) };
}
export function LoadState({ state, children }) {
  if (state.loading) return <p className="loading" role="status">Hämtar information…</p>;
  if (state.error) return <ErrorBox error={state.error} retry={state.retry} />;
  return children(state.data);
}
export function useMutation(onSuccess) {
  const [busy, setBusy] = useState(false), [error, setError] = useState(null);
  async function submit(path, body) {
    setBusy(true); setError(null);
    try { const result = await api(path, { method: 'POST', body: JSON.stringify(body) }); onSuccess(result); }
    catch (error) { setError(error); } finally { setBusy(false); }
  }
  return { busy, error, submit };
}
