import React from 'react';
import { ErrorBox } from '@/components/error/ErrorBox';
export function LoadState({ state, children }) {
  if (state.loading)
    return (
      <p className="loading" role="status">
        Hämtar information…
      </p>
    );
  if (state.error) return <ErrorBox error={state.error} retry={state.retry} />;
  return children(state.data);
}
