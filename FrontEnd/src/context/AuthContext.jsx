import React, { createContext, useContext, useEffect, useState } from 'react';
import { SESSION_KEY, readSession } from '../services/api';
import { authApi } from '../services/endpoints';
const AuthContext = createContext(null);
export function AuthProvider({ children }) {
  const [session, setSession] = useState(readSession);
  const [checking, setChecking] = useState(() => Boolean(readSession()?.token));
  function logout() { sessionStorage.removeItem(SESSION_KEY); setSession(null); }
  useEffect(() => {
    const expired = () => logout();
    window.addEventListener('edutrack:expired', expired);
    const initial = readSession();
    let active = true;
    if (initial?.token) authApi.me().then(user => {
      if (!active || readSession()?.token !== initial.token) return;
      const next = { token: initial.token, user };
      sessionStorage.setItem(SESSION_KEY, JSON.stringify(next)); setSession(next);
    }).catch(() => { if (active && readSession()?.token === initial.token) logout(); })
      .finally(() => { if (active) setChecking(false); });
    else setChecking(false);
    return () => { active = false; window.removeEventListener('edutrack:expired', expired); };
  }, []);
  async function login(values) {
    const result = await authApi.login(values);
    sessionStorage.setItem(SESSION_KEY, JSON.stringify(result)); setSession(result);
  }
  return <AuthContext.Provider value={{ user: session?.user, checking, login, logout, isTeacher: session?.user?.designation === 'Teacher' }}>{children}</AuthContext.Provider>;
}
export const useAuth = () => useContext(AuthContext);
