import React from 'react';
import { useMutation, ErrorBox } from '@/components';
export function Start({ advice, user, refresh }) {
  const mutation = useMutation(refresh);
  if (advice.status !== 'Assigned' || advice.assignedTechnicianId !== user.id)
    return null;
  return (
    <section className="panel">
      <h2>Påbörja hantering</h2>
      <p className="muted">
        Starta uppdraget innan du lämnar en återrapport, även om kontrollen
        senare visar sig omöjlig.
      </p>
      {mutation.error && <ErrorBox error={mutation.error} retry={refresh} />}
      <button
        disabled={mutation.busy}
        onClick={() =>
          mutation.submit(`/advice/${advice.id}/start`, {
            version: advice.version,
          })
        }
      >
        {mutation.busy ? 'Startar…' : 'Påbörja uppdrag →'}
      </button>
    </section>
  );
}
