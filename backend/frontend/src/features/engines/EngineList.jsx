import React from 'react';
import {
  Badge,
  date,
  label,
  LoadState,
  timestamp,
  useApi,
  useMutation,
  ErrorBox,
} from '@/components';
export function Engines() {
  const state = useApi('/engines');
  return (
    <>
      <div className="page-heading">
        <div>
          <p className="eyebrow">DEMOKATALOG</p>
          <h1>Våra motorer</h1>
          <p className="muted">
            Endast motorer registrerade hos din återförsäljare.
          </p>
        </div>
      </div>
      <section className="panel">
        <LoadState state={state}>
          {(engines) =>
            engines.length === 0 ? (
              <p className="empty">Inga motorer registrerade.</p>
            ) : (
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>Serienummer</th>
                      <th>Modell</th>
                      <th>Drifttimmar (demo)</th>
                      <th>Återförsäljare</th>
                    </tr>
                  </thead>
                  <tbody>
                    {engines.map((engine) => (
                      <tr key={engine.id}>
                        <td>{engine.serialNumber}</td>
                        <td>{engine.model}</td>
                        <td>{engine.operationalHours} h</td>
                        <td>{engine.dealershipName}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )
          }
        </LoadState>
      </section>
    </>
  );
}
