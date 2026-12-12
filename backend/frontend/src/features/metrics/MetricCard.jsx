import React from 'react';
export function MetricCard({ title, value }) {
  return (
    <article className="metric">
      <p>{title}</p>
      <strong>
        {value?.percentage == null
          ? 'Ej mätbart'
          : `${value.percentage.toLocaleString('sv-SE')} %`}
      </strong>
      <small>
        {value
          ? `${value.numerator} / ${value.denominator} råd`
          : 'Avgränsning saknas'}
      </small>
    </article>
  );
}
