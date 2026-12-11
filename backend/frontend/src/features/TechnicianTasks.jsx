import React from 'react';
import { AdviceList } from '../AdviceList';
import { ErrorBox, useMutation } from '../components';
function Tasks(props) { return <AdviceList {...props} title="Tillgängliga uppdrag" subtitle="Dina tilldelade råd och återförsäljarens öppna råd enligt konfigurerade regler." />; }
function Start({ advice, user, refresh }) {
  const mutation = useMutation(refresh);
  if (advice.status !== 'Assigned' || advice.assignedTechnicianId !== user.id) return null;
  return <section className="panel"><h2>Påbörja hantering</h2><p className="muted">Starta uppdraget innan du lämnar en återrapport, även om kontrollen senare visar sig omöjlig.</p>
    {mutation.error && <ErrorBox error={mutation.error} retry={refresh} />}<button disabled={mutation.busy} onClick={() => mutation.submit(`/advice/${advice.id}/start`, { version: advice.version })}>{mutation.busy ? 'Startar…' : 'Påbörja uppdrag →'}</button></section>;
}
export const pages = [{ id: 'tasks', title: '▦ Mina uppdrag', roles: ['Technician'], order: 1, component: Tasks }];
export const detailPanels = [{ id: 'start', roles: ['Technician'], order: 3, component: Start }];
