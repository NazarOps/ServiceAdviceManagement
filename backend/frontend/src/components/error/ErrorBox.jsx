import React from 'react';
export function ErrorBox({ error, retry }) {
  return (
    <div className="error" role="alert">
      <strong>{error.message}</strong>
      {error.errors && (
        <ul>
          {Object.entries(error.errors).flatMap(([field, messages]) =>
            messages.map((message) => (
              <li key={`${field}-${message}`}>{message}</li>
            )),
          )}
        </ul>
      )}
      {retry && (
        <button className="secondary" onClick={retry}>
          Försök igen
        </button>
      )}
    </div>
  );
}
