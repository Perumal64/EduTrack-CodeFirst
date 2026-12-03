import React from 'react';
import { HashRouter, Navigate, Outlet, Route, Routes } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import Layout from './components/Layout';
import { Login, Register } from './pages/AuthPages';
import Dashboard from './pages/Dashboard';
import Catalog from './pages/Catalog';
import Profile from './pages/Profile';
function Protected(){const {user,checking}=useAuth();if(checking)return <div className="empty" role="status">Checking your session…</div>;return user?<Outlet/>:<Navigate to="/login" replace/>;}
export default function App(){return <HashRouter><AuthProvider><Routes><Route path="/login" element={<Login/>}/><Route path="/register" element={<Register/>}/><Route element={<Protected/>}><Route element={<Layout/>}><Route path="/dashboard" element={<Dashboard/>}/><Route path="/courses" element={<Catalog key="course" kind="course"/>}/><Route path="/resources" element={<Catalog key="resource" kind="resource"/>}/><Route path="/profile" element={<Profile/>}/></Route></Route><Route path="*" element={<Navigate to="/dashboard" replace/>}/></Routes></AuthProvider></HashRouter>}
