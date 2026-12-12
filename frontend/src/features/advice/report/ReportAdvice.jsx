import React from 'react';
import { ReportForm } from './ReportForm';
function Report(props) {
  return props.advice.status === 'InProgress' &&
    props.advice.assignedTechnicianId === props.user.id ? (
    <ReportForm {...props} />
  ) : null;
}
export const detailPanels = [
  { id: 'report-form', roles: ['Technician'], order: 4, component: Report },
];
