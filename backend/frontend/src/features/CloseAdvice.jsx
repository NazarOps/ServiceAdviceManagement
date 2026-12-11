import React, { useState } from 'react';
import { ErrorBox, LoadState, useApi, useMutation } from '../components';
function CloseForm({ advice, refresh }) {
  const [read, setRead] = useState(false);
  const state = useApi(`/advice/${advice.id}/report`);
  const mutation = useMutation(refresh);
  return <section className="panel"><h2>Avsluta servicerådet</h2><p className="muted">Rådet kan avslutas även om problemet kvarstår. Rapporten bevaras och rådet kan inte återöppnas.</p><LoadState state={state}>{() => <div className="stack">
    <label className="check-label"><input type="checkbox" checked={read} onChange={event => setRead(event.target.checked)} /> Jag har läst återrapporten ovan.</label>
    {mutation.error && <ErrorBox error={mutation.error} retry={refresh} />}<div><button disabled={!read || mutation.busy} onClick={() => mutation.submit(`/advice/${advice.id}/close`, { version: advice.version, reportRead: read })}>{mutation.busy ? 'Avslutar…' : 'Avsluta råd'}</button></div>
  </div>}</LoadState></section>;
}
function Close(props) { return props.advice.status === 'Reported' ? <CloseForm {...props} /> : null; }
export const detailPanels = [{ id: 'close', roles: ['Analyst'], order: 6, component: Close }];
