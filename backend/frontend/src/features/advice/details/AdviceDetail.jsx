import React from 'react';
import { Badge, date, label, LoadState, timestamp, useApi } from '@/components';
export function AdviceDetail(props) {
  const state = useApi(`/advice/${props.id}`, props.revision);
  return (
    <>
      <button className="text-button back" onClick={props.back}>
        ← Tillbaka till översikten
      </button>
      <LoadState state={state}>
        {(advice) => (
          <>
            <div className="page-heading">
              <div>
                <p className="eyebrow">
                  {advice.engine.serialNumber} · {label(advice.type)}
                </p>
                <h1>{advice.title}</h1>
                <p className="muted">{advice.engine.dealershipName}</p>
              </div>
              <div className="actions">
                <Badge value={advice.priority} />
                <Badge value={advice.status} />
              </div>
            </div>
            <section className="panel">
              <h2>Serviceråd</h2>
              <p className="prose">{advice.instruction}</p>
              <dl className="metadata">
                <div>
                  <dt>Motor</dt>
                  <dd>
                    {advice.engine.model} · {advice.engine.serialNumber}
                  </dd>
                </div>
                <div>
                  <dt>Drifttimmar (demo)</dt>
                  <dd>{advice.engine.operationalHours} h</dd>
                </div>
                <div>
                  <dt>Förfallodatum</dt>
                  <dd>{date(advice.dueDate)}</dd>
                </div>
                <div>
                  <dt>Skapare</dt>
                  <dd>{advice.analystName}</dd>
                </div>
                <div>
                  <dt>Tekniker</dt>
                  <dd>{advice.assignedTechnicianName || 'Ej tilldelat'}</dd>
                </div>
                <div>
                  <dt>Skickat</dt>
                  <dd>{timestamp(advice.createdAtUtc)}</dd>
                </div>
                {[
                  'assignedAtUtc',
                  'startedAtUtc',
                  'reportedAtUtc',
                  'closedAtUtc',
                  'cancelledAtUtc',
                ]
                  .filter((key) => advice[key])
                  .map((key) => (
                    <div key={key}>
                      <dt>
                        {
                          {
                            assignedAtUtc: 'Tilldelat',
                            startedAtUtc: 'Påbörjat',
                            reportedAtUtc: 'Rapporterat',
                            closedAtUtc: 'Avslutat',
                            cancelledAtUtc: 'Återkallat',
                          }[key]
                        }
                      </dt>
                      <dd>{timestamp(advice[key])}</dd>
                    </div>
                  ))}
                {advice.closedByName && (
                  <div>
                    <dt>Avslutande analytiker</dt>
                    <dd>{advice.closedByName}</dd>
                  </div>
                )}
              </dl>
            </section>
            {props.detailPanels
              .filter((panel) => panel.roles.includes(props.user.role))
              .sort((a, b) => a.order - b.order)
              .map((panel) => (
                <panel.component
                  key={panel.id}
                  {...props}
                  advice={advice}
                  refresh={() => {
                    props.refresh();
                    state.retry();
                  }}
                />
              ))}
          </>
        )}
      </LoadState>
    </>
  );
}
