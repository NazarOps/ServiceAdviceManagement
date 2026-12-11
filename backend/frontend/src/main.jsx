import React, { useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { api, setSession } from './api';
import { ErrorBox, label } from './components';
import './styles.css';
const features = Object.values(import.meta.glob('./features/*.jsx', { eager: true }));
const detailPanels = features.flatMap(feature => feature.detailPanels || []);
const pages = features.flatMap(feature => feature.pages || []);
function Login({ onLogin, notice }) {
  const [busy, setBusy] = useState(false), [error, setError] = useState(null);
  async function login(event) {
    event.preventDefault(); setBusy(true); setError(null);
    const form = new FormData(event.currentTarget);
    try { onLogin(await api('/auth/login', { method: 'POST', body: JSON.stringify(Object.fromEntries(form)) })); }
    catch (error) { setError(error); } finally { setBusy(false); }
  }
  return <main className="login-layout"><section className="login-story"><span className="wordmark">SAM<span className="brand-dot">.</span></span>
    <div><p className="eyebrow">SERVICE ADVICE MANAGEMENT</p><h1>Från insikt<br />till återkoppling.</h1><p>En gemensam plats för serviceråd, ansvar och resultat. Följ varje råd hela vägen tillbaka.</p>
      <div className="flow-preview"><span>01 · Skicka</span><span>02 · Utför</span><span>03 · Följ upp</span></div></div><small>Fiktivt utbildningsprojekt · Endast påhittad data</small></section>
    <section className="login-form"><div><p className="eyebrow">VÄLKOMMEN TILLBAKA</p><h2>Logga in</h2><p className="muted">Använd ditt förberedda demokonto.</p>
      {notice && <p role="status" className="notice">{notice}</p>}<form onSubmit={login}><label>Användarnamn<input name="userName" autoComplete="username" required maxLength={120} /></label>
      <label>Lösenord<input name="password" type="password" autoComplete="current-password" required maxLength={256} /></label>
      {error && <ErrorBox error={error} />}<button disabled={busy}>{busy ? 'Loggar in…' : 'Logga in →'}</button></form><p className="demo-note">Demokonton och körinstruktioner finns i README.</p></div></section></main>;
}
function App() {
  const [user, setUser] = useState(null), [notice, setNotice] = useState('');
  const [view, setView] = useState(null), [adviceId, setAdviceId] = useState(null), [revision, setRevision] = useState(0);
  const available = pages.filter(page => page.roles.includes(user?.role)).sort((a, b) => a.order - b.order);
  const selected = available.find(page => page.id === view) || available[0];
  function logout(message = '') { setSession(null, () => {}); setUser(null); setAdviceId(null); setView(null); setNotice(message); }
  function login(session) { setSession(session.accessToken, () => logout('Din session har gått ut. Logga in igen.')); setUser(session.user); setNotice(''); }
  useEffect(() => { if (!user) return; const timer = setInterval(() => api('/auth/me').catch(() => {}), 60000); return () => clearInterval(timer); }, [user]);
  if (!user) return <Login onLogin={login} notice={notice} />;
  const Detail = features.find(feature => feature.AdviceDetail)?.AdviceDetail, Page = selected?.component;
  const props = { user, revision, openAdvice: setAdviceId, refresh: () => setRevision(value => value + 1), go: id => { setView(id); setAdviceId(null); }, detailPanels };
  return <div className="app-layout"><aside className="sidebar"><a href="#" className="wordmark" onClick={event => { event.preventDefault(); setAdviceId(null); }}>SAM<span className="brand-dot">.</span></a><p className="sidebar-caption">SERVICE ADVICE MANAGEMENT</p>
    <nav aria-label="Huvudmeny">{available.map(page => <button key={page.id} className={selected?.id === page.id && !adviceId ? 'active' : ''} onClick={() => props.go(page.id)}>{page.title}</button>)}</nav>
    <div className="sidebar-bottom"><span className="demo-pill">UTBILDNINGSDEMO</span><p>Påhittade motorer.<br />Spårbara serviceråd.</p></div></aside>
    <div className="workspace"><header className="topbar"><span>{label(user.role)}</span><div><span>{user.userName}</span><button className="text-button" onClick={() => logout()}>Logga ut ↗</button></div></header>
      <main className="content">{adviceId && Detail ? <Detail {...props} id={adviceId} back={() => setAdviceId(null)} /> : Page ? <Page {...props} /> : <p>Inloggningen är klar. Arbetsvyer läggs till i kommande stories.</p>}</main>
      <footer>Fiktivt kurscase · Ingen koppling till riktiga motorer eller system</footer></div></div>;
}
createRoot(document.getElementById('root')).render(<App />);
