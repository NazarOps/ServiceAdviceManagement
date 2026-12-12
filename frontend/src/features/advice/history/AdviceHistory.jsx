import React from 'react';
import { label, LoadState, timestamp, useApi } from '@/components';
function History({ advice, revision }) {
  const state = useApi(`/advice/${advice.id}/events`, revision);
  return (
    <section className="panel">
      <h2>Händelsehistorik</h2>
      <LoadState state={state}>
        {(events) => (
          <ol className="timeline">
            {events.map((event) => (
              <li key={event.id}>
                <strong>{label(event.eventType)}</strong> · {event.actorName}
                <small>{timestamp(event.occurredAtUtc)}</small>
              </li>
            ))}
          </ol>
        )}
      </LoadState>
    </section>
  );
}
export const detailPanels = [
  {
    id: 'history',
    roles: ['Analyst', 'DealerManager', 'Technician'],
    order: 9,
    component: History,
  },
];
