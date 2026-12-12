import React from 'react';
import { AssignmentForm } from '@/features/advice/assignment/AssignmentForm';
function Reassign(props) {
  return props.advice.status === 'Assigned' ? (
    <AssignmentForm {...props} reassign />
  ) : null;
}
export const detailPanels = [
  {
    id: 'reassignment',
    roles: ['DealerManager'],
    order: 2,
    component: Reassign,
  },
];
