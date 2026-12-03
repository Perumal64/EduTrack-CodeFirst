import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { dashboardApi } from '../services/endpoints';
import { errorMessage } from '../services/api';
import { PageHeader, Feedback } from '../components/Common';
export function DashboardStats({ stats, isTeacher }) {
  const metrics=[['Courses',stats.totalCourses,'▤'],['Resources',stats.totalResources,'↗'],['Categories',stats.totalCategories,'◈'],...(isTeacher?[['Total users',stats.totalUsers,'◎'],['Students',stats.totalStudents,'◇'],['Teachers',stats.totalTeachers,'✳']]:[])];
  return <div className="stats">{metrics.map(([name,value,icon])=><article className="stat" key={name}><span className="stat-icon">{icon}</span><p>{name}</p><strong>{value??'—'}</strong></article>)}</div>;
}
export default function Dashboard(){const {user,isTeacher}=useAuth();const [stats,setStats]=useState(null);const [loading,setLoading]=useState(true);const [error,setError]=useState('');const [refresh,setRefresh]=useState(0);
  useEffect(()=>{let active=true;setLoading(true);setError('');dashboardApi.get().then(data=>{if(active)setStats(data);}).catch(e=>{if(active)setError(errorMessage(e));}).finally(()=>{if(active)setLoading(false);});return()=>{active=false;};},[refresh]);
  const max=Math.max(1,...(stats?.coursesByCategory||[]).map(c=>c.courseCount));
  return <><PageHeader title="Overview" description="Your learning workspace at a glance." action={<button className="secondary" onClick={()=>setRefresh(v=>v+1)}>↻ Refresh</button>}/><section className="hero"><div><span className="hero-tag">{user.designation.toUpperCase()} PORTAL</span><h2>Welcome back, {user.name.split(' ')[0]}.</h2><p>{isTeacher?'Create meaningful learning experiences.':'Explore ideas, discover courses and grow your skills.'}</p><Link className="hero-link" to="/courses">{isTeacher?'Manage courses':'Explore courses'} →</Link></div><div className="hero-art" aria-hidden="true">✳<span>▤</span></div></section><Feedback error={error} loading={loading}/>{stats&&<><DashboardStats stats={stats} isTeacher={isTeacher}/><section className="panel chart"><p className="eyebrow">COURSE CATALOGUE</p><h2>Courses by category</h2>{(stats.coursesByCategory||[]).map(c=><div className="bar-row" key={c.categoryId}><span>{c.categoryName}</span><div className="bar-track"><div style={{width:`${100*c.courseCount/max}%`}}/></div><strong>{c.courseCount}</strong></div>)}</section></>}</>;
}
