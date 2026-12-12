import React from 'react';
import { LoadState, useApi } from '@/components';
import { MetricCard } from './MetricCard';
function Metrics() {
  const state = useApi('/metrics');
  return (
    <>
      <div className="page-heading">
        <div>
          <p className="eyebrow">FRÅN ÅTERRAPPORT TILL INSIKT</p>
          <h1>Uppföljning</h1>
          <p className="muted">
            Svarsfrekvens och träffsäkerhet för samtliga analytikers råd.
          </p>
        </div>
        <button className="secondary" onClick={state.retry}>
          Uppdatera ↻
        </button>
      </div>
      <LoadState state={state}>
        {(data) => (
          <>
            {data.note && <p className="notice">{data.note}</p>}
            <div className="metrics">
              <MetricCard title="Svarsfrekvens" value={data.responseRate} />
              <MetricCard title="Träffsäkerhet" value={data.accuracy} />
              <article className="metric">
                <p>Målvärde för svarsfrekvens</p>
                <strong>{data.responseTarget} %</strong>
                <small>
                  Studentens mål · {data.totalAdvice} råd i databasen
                </small>
              </article>
            </div>
            <section className="panel">
              <h2>Så räknas måtten</h2>
              <p className="muted">{data.scope}</p>
              <p>
                <strong>Svarsfrekvens:</strong> återrapporterade råd / skickade
                råd.
              </p>
              <p>
                <strong>Träffsäkerhet:</strong> rapporter med bekräftad
                avvikelse / samtliga återrapporter.
              </p>
              <p className="field-help">
                Alla kontrollutfall ingår i nämnaren, även ”Kunde inte utföra”.
                Avslutade rapporterade råd ingår. Åtgärdsresultatet påverkar
                inte träffsäkerheten. Noll i nämnaren visas som Ej mätbart.
                Resultaten gäller enbart syntetisk demodata.
              </p>
            </section>
          </>
        )}
      </LoadState>
    </>
  );
}
export const pages = [
  {
    id: 'metrics',
    title: '↗ Uppföljning',
    roles: ['Analyst'],
    order: 3,
    component: Metrics,
  },
];
