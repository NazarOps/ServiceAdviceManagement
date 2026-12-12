import React, { useState } from 'react';
import { DeadlineFields } from '@/features/advice/create/DeadlineFields';
import { ErrorBox, LoadState, useApi, useMutation } from '@/components';

function CreateAdvice({ openAdvice, refresh }) {
  const state = useApi('/engines'),
    options = useApi('/options');
  const [engineId, setEngineId] = useState('');
  const mutation = useMutation((result) => {
    refresh();
    openAdvice(result.id);
  });
  function submit(event) {
    event.preventDefault();
    mutation.submit(
      '/advice',
      Object.fromEntries(new FormData(event.currentTarget)),
    );
  }
  return (
    <>
      <div className="page-heading">
        <div>
          <p className="eyebrow">ANALYS → SERVICE</p>
          <h1>Nytt serviceråd</h1>
          <p className="muted">
            Beskriv misstanken och ge verkstaden en tydlig instruktion.
          </p>
        </div>
      </div>
      <LoadState state={state}>
        {(engines) => (
          <LoadState state={options}>
            {(settings) => (
              <section className="panel">
                {!settings.today && (
                  <p className="notice">
                    Kalenderns tidszon behöver fastställas innan råd kan skickas
                    (O16).
                  </p>
                )}
                {engines.length === 0 ? (
                  <p className="empty">Inga demomotorer finns registrerade.</p>
                ) : (
                  <form onSubmit={submit}>
                    <div className="form-grid">
                      <label>
                        Motor
                        <select
                          name="engineId"
                          required
                          value={engineId}
                          onChange={(event) => setEngineId(event.target.value)}
                        >
                          <option value="">Välj demomotor</option>
                          {engines.map((engine) => (
                            <option key={engine.id} value={engine.id}>
                              {engine.serialNumber} · {engine.model}
                            </option>
                          ))}
                        </select>
                      </label>
                      <label>
                        Mottagare
                        <input
                          readOnly
                          value={
                            engines.find((engine) => engine.id === engineId)
                              ?.dealershipName || 'Härleds från motorn'
                          }
                        />
                        <p className="field-help">
                          Mottagaren bestäms av motorns registrerade
                          tillhörighet.
                        </p>
                      </label>
                      <label className="wide">
                        Rubrik
                        <input name="title" required maxLength={120} />
                      </label>
                      <label>
                        Typ
                        <select name="type">
                          <option value="Inspection">Kontroll</option>
                          <option value="Replacement">Byte</option>
                          <option value="Adjustment">Justering</option>
                        </select>
                      </label>
                      <div />
                      <DeadlineFields options={settings} />
                      <label className="wide">
                        Beskrivning och instruktion
                        <textarea
                          name="instruction"
                          required
                          maxLength={2000}
                        />
                      </label>
                    </div>
                    {mutation.error && <ErrorBox error={mutation.error} />}
                    <div className="actions">
                      <button disabled={mutation.busy || !settings.today}>
                        {mutation.busy ? 'Skickar…' : 'Skicka serviceråd →'}
                      </button>
                      <span className="field-help">
                        Sparas direkt som Skickat.
                      </span>
                    </div>
                  </form>
                )}
              </section>
            )}
          </LoadState>
        )}
      </LoadState>
    </>
  );
}
export const pages = [
  {
    id: 'create',
    title: '＋ Nytt serviceråd',
    roles: ['Analyst'],
    order: 2,
    component: CreateAdvice,
  },
];
