import React, { useState } from 'react';
import { Link, Navigate, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { authApi } from '../services/endpoints';
import { errorMessage } from '../services/api';
import { Feedback } from '../components/Common';
function AuthFrame({ title, subtitle, children }) { return <main className="auth-layout"><section className="auth-brand"><div className="brand"><span className="brand-mark">E<span>.</span></span><div><strong>EduTrack</strong><small>CODE-FIRST EDITION</small></div></div><div><p className="eyebrow">A BETTER WAY TO LEARN</p><h1>Knowledge.<br/>Without limits.</h1><p>One workspace for courses, resources and meaningful learning experiences.</p><div className="orbit">✳</div></div><small>REACT · EF CORE · SQL SERVER</small></section><section className="auth-panel"><div className="auth-form"><p className="eyebrow">WELCOME TO EDUTRACK</p><h2>{title}</h2><p className="muted">{subtitle}</p>{children}</div></section></main>; }
export function Login() {
  const { user, login } = useAuth(); const navigate = useNavigate();
  const [values, setValues] = useState({email:'',password:''}); const [error,setError]=useState(''); const [busy,setBusy]=useState(false);
  if(user) return <Navigate to="/dashboard" replace/>;
  async function submit(e){ e.preventDefault();setBusy(true);setError('');try{await login(values);navigate('/dashboard',{replace:true});}catch(err){setError(errorMessage(err));}finally{setBusy(false);} }
  return <AuthFrame title="Welcome back" subtitle="Sign in to your learning workspace."><form onSubmit={submit}><label>Email<input type="email" name="email" autoComplete="username" value={values.email} onChange={e=>setValues({...values,email:e.target.value})} required/></label><label>Password<input type="password" name="password" autoComplete="current-password" value={values.password} onChange={e=>setValues({...values,password:e.target.value})} required/></label><Feedback error={error}/><button className="primary wide" disabled={busy}>{busy?'Signing in…':'Sign in'}</button></form><p>New to EduTrack? <Link to="/register">Create an account</Link></p></AuthFrame>;
}
export function Register() {
  const {user}=useAuth();const navigate=useNavigate();const [values,setValues]=useState({name:'',dateOfBirth:'',designation:'Student',email:'',password:''});const [error,setError]=useState('');const [busy,setBusy]=useState(false);
  if(user) return <Navigate to="/dashboard" replace/>;
  const change=e=>setValues({...values,[e.target.name]:e.target.value});
  async function submit(e){e.preventDefault();setBusy(true);setError('');try{await authApi.register(values);navigate('/login',{replace:true,state:{registered:true}});}catch(err){setError(errorMessage(err));}finally{setBusy(false);}}
  return <AuthFrame title="Create your account" subtitle="Choose your role and start learning."><form onSubmit={submit}><label>Full name<input name="name" value={values.name} onChange={change} required minLength={2} maxLength={100}/></label><label>Date of birth<input type="date" name="dateOfBirth" value={values.dateOfBirth} onChange={change} required max={new Date(Date.now()-86400000).toISOString().slice(0,10)}/></label><label>Designation<select name="designation" value={values.designation} onChange={change}><option>Student</option><option>Teacher</option></select></label><label>Email<input type="email" name="email" value={values.email} onChange={change} required maxLength={255}/></label><label>Password<input type="password" name="password" autoComplete="new-password" value={values.password} onChange={change} required minLength={8} maxLength={100}/></label><Feedback error={error}/><button className="primary wide" disabled={busy}>{busy?'Creating account…':'Create account'}</button></form><p>Already registered? <Link to="/login">Sign in</Link></p></AuthFrame>;
}
