import React from 'react';
import { CloseForm } from './CloseForm';
function Close(props) {
  return props.advice.status === 'Reported' ? <CloseForm {...props} /> : null;
}
export const detailPanels = [
  { id: 'close', roles: ['Analyst'], order: 6, component: Close },
];
