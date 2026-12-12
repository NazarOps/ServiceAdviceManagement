import React from 'react';
import { label } from '@/lib/format';
export function Badge({ value }) {
  return <span className={`badge ${value}`}>{label(value)}</span>;
}
