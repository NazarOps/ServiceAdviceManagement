import React, { useState } from 'react';
import { ErrorBox, label, LoadState, useApi, useMutation } from '@/components';
export function ReportForm({ advice, refresh }) {
  const options = useApi('/options');
  const [inspection, setInspection] = useState(''),
    [resolution, setResolution] = useState('');
  const mutation = useMutation(refresh);
  const explanationRequired =
    ['Inconclusive', 'UnableToPerform'].includes(inspection) ||
    ['PartiallyResolved', 'UnableToResolve', 'NotPerformed'].includes(
      resolution,
    );
  function submit(event) {
    event.preventDefault();
    const form = Object.fromEntries(new FormData(event.currentTarget));
    mutation.submit(`/advice/${advice.id}/report`, {
      ...form,
      workDurationMinutes: Number(form.workDurationMinutes),
      version: advice.version,
    });
  }
  return (
    <section className="panel">
      <h2>Lämna återrapport</h2>
      <p className="muted">
        Skilj kontrollens utfall från åtgärdens resultat. En sparad rapport
        bevaras.
      </p>
      <LoadState state={options}>
        {(settings) => (
          <>
            {settings.minimumWorkDurationMinutes === null && (
              <p className="notice">
                Arbetstidens miniminivå behöver fastställas före rapportering
                (O15).
              </p>
            )}
            <form onSubmit={submit}>
              <div className="form-grid">
                <label>
                  Kontrollutfall
                  <select
                    name="inspectionOutcome"
                    required
                    value={inspection}
                    onChange={(event) => setInspection(event.target.value)}
                  >
                    <option value="">Välj kontrollutfall</option>
                    {[
                      'Confirmed',
                      'NotConfirmed',
                      'Inconclusive',
                      'UnableToPerform',
                    ].map((value) => (
                      <option key={value} value={value}>
                        {label(value)}
                      </option>
                    ))}
                  </select>
                </label>
                <label>
                  Åtgärdsresultat
                  <select
                    name="resolutionOutcome"
                    required
                    value={resolution}
                    onChange={(event) => setResolution(event.target.value)}
                  >
                    <option value="">Välj åtgärdsresultat</option>
                    {[
                      'Resolved',
                      'PartiallyResolved',
                      'UnableToResolve',
                      'NotRequired',
                      'NotPerformed',
                    ].map((value) => (
                      <option key={value} value={value}>
                        {label(value)}
                      </option>
                    ))}
                  </select>
                </label>
                <label>
                  Vad hittades?
                  <textarea name="findings" required maxLength={2000} />
                </label>
                <label>
                  Vad gjordes?
                  <textarea name="actionsTaken" required maxLength={2000} />
                </label>
                <label>
                  Faktisk arbetstid (minuter)
                  <input
                    name="workDurationMinutes"
                    type="number"
                    step="1"
                    min={settings.minimumWorkDurationMinutes ?? undefined}
                    required
                  />
                  <p className="field-help">
                    Ange arbetad tid manuellt, utan väntetid.
                  </p>
                </label>
                <label>
                  Förklaring{' '}
                  {explanationRequired ? '(obligatorisk)' : '(vid behov)'}
                  <textarea
                    name="explanation"
                    required={explanationRequired}
                    maxLength={2000}
                  />
                </label>
              </div>
              {mutation.error && (
                <ErrorBox
                  error={mutation.error}
                  retry={mutation.error.status === 409 ? refresh : undefined}
                />
              )}
              <div>
                <button
                  disabled={
                    mutation.busy ||
                    settings.minimumWorkDurationMinutes === null
                  }
                >
                  {mutation.busy ? 'Sparar…' : 'Spara återrapport →'}
                </button>
              </div>
            </form>
          </>
        )}
      </LoadState>
    </section>
  );
}
