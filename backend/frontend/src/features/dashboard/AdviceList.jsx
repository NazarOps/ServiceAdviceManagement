import React, { useState } from 'react';
import { Badge, date, label, LoadState, useApi } from '@/components';

export function AdviceList({
  openAdvice,
  revision,
  title = 'Serviceråd',
  subtitle,
  create,
  user,
}) {
  const [page, setPage] = useState(1),
    [status, setStatus] = useState('');
  const state = useApi(
    `/advice?page=${page}&pageSize=20${status ? `&status=${status}` : ''}`,
    revision,
  );
  return (
    <>
      <div className="page-heading">
        <div>
          <p className="eyebrow">SERVICEÖVERSIKT</p>
          <h1>{title}</h1>
          <p className="muted">{subtitle}</p>
        </div>
        {create && <button onClick={create}>＋ Nytt serviceråd</button>}
      </div>
      <section className="panel">
        <div className="panel-header">
          <h2>Råd och status</h2>
          <button className="text-button" onClick={state.retry}>
            Uppdatera ↻
          </button>
        </div>
        <div className="table-toolbar">
          <label>
            Status
            <select
              value={status}
              onChange={(event) => {
                setStatus(event.target.value);
                setPage(1);
              }}
            >
              <option value="">Alla statusar</option>
              {[
                'Sent',
                'Assigned',
                'InProgress',
                'Reported',
                'Closed',
                'Cancelled',
              ].map((value) => (
                <option key={value} value={value}>
                  {label(value)}
                </option>
              ))}
            </select>
          </label>
        </div>
        <LoadState state={state}>
          {(data) => (
            <>
              {data.items.length === 0 ? (
                <div className="empty">
                  <h3>Inga serviceråd att visa</h3>
                  <p>Nya råd och uppdrag visas här.</p>
                </div>
              ) : (
                <div className="table-wrap">
                  <table>
                    <thead>
                      <tr>
                        <th>Serviceråd / motor</th>
                        <th>Återförsäljare</th>
                        <th>Prioritet</th>
                        <th>Status</th>
                        <th>Förfaller</th>
                        <th>Tekniker</th>
                      </tr>
                    </thead>
                    <tbody>
                      {data.items.map((advice) => (
                        <tr key={advice.id}>
                          <td>
                            <button
                              className="text-button"
                              onClick={() => openAdvice(advice.id)}
                            >
                              {advice.title}
                            </button>
                            <small>
                              {advice.engine.serialNumber} ·{' '}
                              {label(advice.type)}
                            </small>
                          </td>
                          <td>{advice.engine.dealershipName}</td>
                          <td>
                            <Badge value={advice.priority} />
                          </td>
                          <td>
                            <Badge value={advice.status} />
                          </td>
                          <td>
                            {date(advice.dueDate)}
                            {advice.isOverdue && (
                              <small className="late">Försenat</small>
                            )}
                          </td>
                          <td>
                            {advice.assignedTechnicianName || 'Ej tilldelat'}
                            {advice.assignedTechnicianId === user.id && (
                              <small>Ditt uppdrag</small>
                            )}
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
              <div className="pager">
                <span>
                  {data.total} råd · Sida {page}
                </span>
                <button
                  className="secondary"
                  disabled={page === 1}
                  onClick={() => setPage((value) => value - 1)}
                >
                  Föregående
                </button>
                <button
                  className="secondary"
                  disabled={page * data.pageSize >= data.total}
                  onClick={() => setPage((value) => value + 1)}
                >
                  Nästa
                </button>
              </div>
            </>
          )}
        </LoadState>
      </section>
    </>
  );
}
