import React, { useState } from 'react';
import { label } from '@/components';

export function DeadlineFields({ options }) {
  const [priority, setPriority] = useState('Medium');
  const maxDate = options.today ? new Date(`${options.today}T12:00:00Z`) : null;
  if (maxDate)
    maxDate.setUTCDate(maxDate.getUTCDate() + options.deadlineDays[priority]);
  return (
    <>
      <label>
        Prioritet
        <select
          name="priority"
          value={priority}
          onChange={(event) => setPriority(event.target.value)}
        >
          {['Low', 'Medium', 'High'].map((value) => (
            <option key={value} value={value}>
              {label(value)}
            </option>
          ))}
        </select>
      </label>
      <label>
        Förfallodatum
        <input
          name="dueDate"
          type="date"
          required
          min={options.today || undefined}
          max={maxDate?.toISOString().slice(0, 10)}
        />
        <p className="field-help">
          Högst {options.deadlineDays[priority]} kalenderdagar från skickat råd
          till återrapport.
        </p>
      </label>
    </>
  );
}
