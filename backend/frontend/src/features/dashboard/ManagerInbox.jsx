import React from 'react';
import { AdviceList } from '@/features/dashboard/AdviceList';
import { Engines } from '@/features/engines/EngineList';

function ManagerInbox(props) {
  return (
    <AdviceList
      {...props}
      title="Återförsäljarens inkorg"
      subtitle="Fördela och följ upp serviceråd för din återförsäljare."
    />
  );
}
export const pages = [
  {
    id: 'inbox',
    title: '▦ Inkorg',
    roles: ['DealerManager'],
    order: 1,
    component: ManagerInbox,
  },
  {
    id: 'engines',
    title: '◉ Våra motorer',
    roles: ['DealerManager'],
    order: 2,
    component: Engines,
  },
];
