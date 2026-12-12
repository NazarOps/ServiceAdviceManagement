import React, { useState } from 'react';
import { api } from '@/lib/api';
import { ErrorBox } from '@/components';
export function Login({ onLogin, notice }) {
  const [busy, setBusy] = useState(false),
    [error, setError] = useState(null);
  async function login(event) {
    event.preventDefault();
    setBusy(true);
    setError(null);
    const form = new FormData(event.currentTarget);
    try {
      onLogin(
        await api('/auth/login', {
          method: 'POST',
          body: JSON.stringify(Object.fromEntries(form)),
        }),
      );
    } catch (error) {
      setError(error);
    } finally {
      setBusy(false);
    }
  }
  return (
    <main className="login-layout">
      <section className="login-story">
        <span className="wordmark">
          SAM<span className="brand-dot">.</span>
        </span>
        <div>
          <p className="eyebrow">SERVICE ADVICE MANAGEMENT</p>
          <h1>
            Från insikt
            <br />
            till återkoppling.
          </h1>
          <p>
            En gemensam plats för serviceråd, ansvar och resultat. Följ varje
            råd hela vägen tillbaka.
          </p>
          <div className="flow-preview">
            <span>01 · Skicka</span>
            <span>02 · Utför</span>
            <span>03 · Följ upp</span>
          </div>
        </div>
        <small>Fiktivt utbildningsprojekt · Endast påhittad data</small>
      </section>
      <section className="login-form">
        <div>
          <p className="eyebrow">VÄLKOMMEN TILLBAKA</p>
          <h2>Logga in</h2>
          <p className="muted">Använd ditt förberedda demokonto.</p>
          {notice && (
            <p role="status" className="notice">
              {notice}
            </p>
          )}
          <form onSubmit={login}>
            <label>
              Användarnamn
              <input
                name="userName"
                autoComplete="username"
                required
                maxLength={120}
              />
            </label>
            <label>
              Lösenord
              <input
                name="password"
                type="password"
                autoComplete="current-password"
                required
                maxLength={256}
              />
            </label>
            {error && <ErrorBox error={error} />}
            <button disabled={busy}>
              {busy ? 'Loggar in…' : 'Logga in →'}
            </button>
          </form>
          <p className="demo-note">
            Demokonton och körinstruktioner finns i README.
          </p>
        </div>
      </section>
    </main>
  );
}
