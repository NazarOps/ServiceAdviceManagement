import React from 'react';
import { ReportContent } from './ReportContent';
function Report(props) {
  return ['Reported', 'Closed'].includes(props.advice.status) ? (
    <ReportContent {...props} />
  ) : (
    <section className="panel">
      <h2>Återrapport</h2>
      <p className="muted">Rapport saknas.</p>
    </section>
  );
}
export const detailPanels = [
  {
    id: 'report',
    roles: ['Analyst', 'DealerManager', 'Technician'],
    order: 5,
    component: Report,
  },
];
