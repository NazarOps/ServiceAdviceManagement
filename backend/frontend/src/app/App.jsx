import React, { useEffect, useState } from 'react';
import { api, setSession } from '@/lib/api';
import { label } from '@/components';
import { Login } from '@/features/auth/Login';
import { pages, detailPanels, AdviceDetail } from '@/features';
export function App() {
  const [user, setUser] = useState(null),
    [notice, setNotice] = useState('');
  const [view, setView] = useState(null),
    [adviceId, setAdviceId] = useState(null),
    [revision, setRevision] = useState(0);
  const available = pages
    .filter((page) => page.roles.includes(user?.role))
    .sort((a, b) => a.order - b.order);
  const selected = available.find((page) => page.id === view) || available[0];
  function logout(message = '') {
    setSession(null, () => {});
    setUser(null);
    setAdviceId(null);
    setView(null);
    setNotice(message);
  }
  function login(session) {
    setSession(session.accessToken, () =>
      logout('Din session har gått ut. Logga in igen.'),
    );
    setUser(session.user);
    setNotice('');
  }
  useEffect(() => {
    if (!user) return;
    const timer = setInterval(() => api('/auth/me').catch(() => {}), 60000);
    return () => clearInterval(timer);
  }, [user]);
  if (!user) return <Login onLogin={login} notice={notice} />;
  const Detail = AdviceDetail,
    Page = selected?.component;
  const props = {
    user,
    revision,
    openAdvice: setAdviceId,
    refresh: () => setRevision((value) => value + 1),
    go: (id) => {
      setView(id);
      setAdviceId(null);
    },
    detailPanels,
  };
  return (
    <div className="app-layout">
      <aside className="sidebar">
        <a
          href="#"
          className="wordmark"
          onClick={(event) => {
            event.preventDefault();
            setAdviceId(null);
          }}
        >
          SAM<span className="brand-dot">.</span>
        </a>
        <p className="sidebar-caption">SERVICE ADVICE MANAGEMENT</p>
        <nav aria-label="Huvudmeny">
          {available.map((page) => (
            <button
              key={page.id}
              className={selected?.id === page.id && !adviceId ? 'active' : ''}
              onClick={() => props.go(page.id)}
            >
              {page.title}
            </button>
          ))}
        </nav>
        <div className="sidebar-bottom">
          <span className="demo-pill">UTBILDNINGSDEMO</span>
          <p>
            Påhittade motorer.
            <br />
            Spårbara serviceråd.
          </p>
        </div>
      </aside>
      <div className="workspace">
        <header className="topbar">
          <span>{label(user.role)}</span>
          <div>
            <span>{user.userName}</span>
            <button className="text-button" onClick={() => logout()}>
              Logga ut ↗
            </button>
          </div>
        </header>
        <main className="content">
          {adviceId && Detail ? (
            <Detail {...props} id={adviceId} back={() => setAdviceId(null)} />
          ) : Page ? (
            <Page {...props} />
          ) : (
            <p>
              Inloggningen är klar. Arbetsvyer läggs till i kommande stories.
            </p>
          )}
        </main>
        <footer>
          Fiktivt kurscase · Ingen koppling till riktiga motorer eller system
        </footer>
      </div>
    </div>
  );
}
