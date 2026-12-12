import React from 'react';
import { AdviceList } from '@/features/dashboard/AdviceList';
import { Start } from '@/features/advice/start/StartAdvice';
function Tasks(props) {
  return (
    <AdviceList
      {...props}
      title="Tillgängliga uppdrag"
      subtitle="Dina tilldelade råd och återförsäljarens öppna råd enligt konfigurerade regler."
    />
  );
}
export const pages = [
  {
    id: 'tasks',
    title: '▦ Mina uppdrag',
    roles: ['Technician'],
    order: 1,
    component: Tasks,
  },
];
export const detailPanels = [
  { id: 'start', roles: ['Technician'], order: 3, component: Start },
];
