import React from 'react';
import { ErrorBox, LoadState, useApi, useMutation } from '@/components';

export function AssignmentForm({ advice, refresh, reassign = false }) {
  const state = useApi('/technicians');
  const mutation = useMutation(refresh);
  function submit(event) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    mutation.submit(
      `/advice/${advice.id}/${reassign ? 'reassignment' : 'assignment'}`,
      { technicianId: form.get('technicianId'), version: advice.version },
    );
  }
  return (
    <section className="panel">
      <h2>{reassign ? 'Byt ansvarig tekniker' : 'Tilldela tekniker'}</h2>
      <p className="muted">Välj en aktiv tekniker hos din återförsäljare.</p>
      <LoadState state={state}>
        {(technicians) => (
          <form onSubmit={submit}>
            <label>
              Tekniker
              <select name="technicianId" required defaultValue="">
                <option value="">Välj tekniker</option>
                {technicians
                  .filter((tech) => tech.id !== advice.assignedTechnicianId)
                  .map((tech) => (
                    <option key={tech.id} value={tech.id}>
                      {tech.userName}
                    </option>
                  ))}
              </select>
            </label>
            {mutation.error && (
              <ErrorBox
                error={mutation.error}
                retry={mutation.error.status === 409 ? refresh : undefined}
              />
            )}
            <div>
              <button disabled={mutation.busy}>
                {mutation.busy
                  ? 'Sparar…'
                  : reassign
                    ? 'Byt tekniker'
                    : 'Tilldela råd'}
              </button>
            </div>
          </form>
        )}
      </LoadState>
    </section>
  );
}
