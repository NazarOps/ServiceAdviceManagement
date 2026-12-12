import React from 'react';
import { label, LoadState, timestamp, useApi } from '@/components';
export function ReportContent({ advice, revision }) {
  const state = useApi(`/advice/${advice.id}/report`, revision);
  return (
    <section className="panel">
      <h2>Återrapport</h2>
      <LoadState state={state}>
        {(report) => (
          <>
            <dl className="metadata">
              <div>
                <dt>Kontrollutfall</dt>
                <dd>{label(report.inspectionOutcome)}</dd>
              </div>
              <div>
                <dt>Åtgärdsresultat</dt>
                <dd>{label(report.resolutionOutcome)}</dd>
              </div>
              <div>
                <dt>Arbetstid</dt>
                <dd>{report.workDurationMinutes} minuter</dd>
              </div>
              <div>
                <dt>Rapportör</dt>
                <dd>{report.reportedByName}</dd>
              </div>
              <div>
                <dt>Rapporterat</dt>
                <dd>{timestamp(report.reportedAtUtc)}</dd>
              </div>
            </dl>
            <h3>Fynd</h3>
            <p className="prose">{report.findings}</p>
            <h3>Åtgärder</h3>
            <p className="prose">{report.actionsTaken}</p>
            {report.explanation && (
              <>
                <h3>Förklaring</h3>
                <p className="prose">{report.explanation}</p>
              </>
            )}
          </>
        )}
      </LoadState>
    </section>
  );
}
