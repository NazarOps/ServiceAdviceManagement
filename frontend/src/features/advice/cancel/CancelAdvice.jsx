import React, { useState } from 'react';
import { ErrorBox, useMutation } from '@/components';
function Cancel({ advice, refresh }) {
  const [confirm, setConfirm] = useState(false);
  const mutation = useMutation(refresh);
  if (advice.status !== 'Sent') return null;
  return (
    <section className="panel">
      <h2>Återkalla före tilldelning</h2>
      <p className="muted">Återkallade råd bevaras i historiken.</p>
      {mutation.error && <ErrorBox error={mutation.error} retry={refresh} />}
      {confirm ? (
        <div className="notice">
          <p>Vill du återkalla detta serviceråd?</p>
          <div className="actions">
            <button
              className="danger"
              disabled={mutation.busy}
              onClick={() =>
                mutation.submit(`/advice/${advice.id}/cancel`, {
                  version: advice.version,
                })
              }
            >
              Bekräfta återkallning
            </button>
            <button
              className="secondary"
              disabled={mutation.busy}
              onClick={() => setConfirm(false)}
            >
              Avbryt
            </button>
          </div>
        </div>
      ) : (
        <button className="secondary" onClick={() => setConfirm(true)}>
          Återkalla råd
        </button>
      )}
    </section>
  );
}
export const detailPanels = [
  { id: 'cancel', roles: ['Analyst'], order: 7, component: Cancel },
];
