import React from 'react';
import { AssignmentForm } from '@/features/advice/assignment/AssignmentForm';
function Assign(props) {
  return props.advice.status === 'Sent' ? <AssignmentForm {...props} /> : null;
}
export const detailPanels = [
  { id: 'assignment', roles: ['DealerManager'], order: 1, component: Assign },
];
