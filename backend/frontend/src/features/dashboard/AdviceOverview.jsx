import React from 'react';
import { AdviceList } from '@/features/dashboard/AdviceList';

function Overview(props) {
  return (
    <AdviceList
      {...props}
      title="Samtliga serviceråd"
      subtitle="Följ råd från alla analytiker, från skickat till avslutat."
      create={() => props.go('create')}
    />
  );
}
export const pages = [
  {
    id: 'advice',
    title: '▦ Serviceråd',
    roles: ['Analyst'],
    order: 1,
    component: Overview,
  },
];
