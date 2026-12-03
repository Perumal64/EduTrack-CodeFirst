import React, { useEffect, useState } from 'react';
import { NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
const links = [['/dashboard','◈','Overview'],['/courses','▤','Courses'],['/resources','↗','Resources'],['/profile','◎','Profile']];
export default function Layout() {
  const { user, logout } = useAuth();
  const [dark, setDark] = useState(() => localStorage.getItem('edutrack-theme') === 'dark');
  useEffect(() => { document.documentElement.dataset.theme = dark ? 'dark' : 'light'; localStorage.setItem('edutrack-theme', dark ? 'dark' : 'light'); }, [dark]);
  return <div className="shell"><aside className="sidebar"><div className="brand"><span className="brand-mark">E<span>.</span></span><div><strong>EduTrack</strong><small>CODE-FIRST EDITION</small></div></div><p className="nav-label">WORKSPACE</p><nav>{links.map(([to, icon, label]) => <NavLink key={to} to={to}><span aria-hidden="true">{icon}</span>{label}</NavLink>)}</nav><div className="sidebar-bottom"><span className="online">●</span> EF Core workspace<p>Learn. Build. Evolve.</p><button className="logout" onClick={logout}>↪ Sign out</button></div></aside><main className="main"><div className="topbar"><span className="top-label">YOUR LEARNING SPACE</span><div className="top-actions"><button className="icon-button" aria-label="Toggle theme" onClick={() => setDark(v=>!v)}>{dark?'☀':'☾'}</button><div className="avatar">{user.name?.[0]?.toUpperCase()}</div><div><strong>{user.name}</strong><small>{user.designation}</small></div></div></div><div className="content"><Outlet/></div></main></div>;
}
