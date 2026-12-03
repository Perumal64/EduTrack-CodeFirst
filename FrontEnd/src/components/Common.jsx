import React, { useEffect, useRef } from 'react';
export function PageHeader({ eyebrow = 'LEARNING WORKSPACE', title, description, action }) {
  return <header className="page-header"><div><p className="eyebrow">{eyebrow}</p><h1>{title}</h1><p className="muted">{description}</p></div>{action}</header>;
}
export function TeacherActions({ isTeacher, children }) { return isTeacher ? <>{children}</> : null; }
export function Feedback({ error, notice, loading }) { return <>{loading && <p role="status" className="feedback">Loading…</p>}{error && <p role="alert" className="feedback error">{error}</p>}{notice && <p role="status" className="feedback success">{notice}</p>}</>; }
export function Empty({ children }) { return <div className="empty"><span className="empty-icon">✧</span><h3>Nothing here yet</h3><p>{children}</p></div>; }
export function Modal({ title, onClose, children, busy = false }) {
  const dialog = useRef(null);
  useEffect(() => { const node = dialog.current; node.showModal(); return () => node.close(); }, []);
  return <dialog ref={dialog} className="modal" onCancel={e => { e.preventDefault(); if (!busy) onClose(); }}><div className="modal-head"><h2>{title}</h2><button type="button" className="icon-button" aria-label="Close dialog" onClick={onClose} disabled={busy}>×</button></div>{children}</dialog>;
}
export function safeUrl(value) { try { const url = new URL(value); return ['http:', 'https:'].includes(url.protocol) ? url.href : null; } catch { return null; } }
