import React,{createContext,useContext,useEffect,useMemo,useState} from 'react';
import api from '../services/api';
const AuthContext=createContext(null);
export function AuthProvider({children}){
 const [user,setUser]=useState(()=>{try{return JSON.parse(sessionStorage.getItem('currentUser')||'null')}catch{return null}});
 const [ready,setReady]=useState(false);
 useEffect(()=>{
  let active=true;
  (async()=>{
   const token=sessionStorage.getItem('accessToken');
   if(token){
    try{const {data}=await api.get('/api/auth/me');if(active){setUser(data);sessionStorage.setItem('currentUser',JSON.stringify(data));}}
    catch{sessionStorage.removeItem('accessToken');sessionStorage.removeItem('currentUser');if(active)setUser(null);}
   }else{sessionStorage.removeItem('currentUser');if(active)setUser(null);}
   if(active)setReady(true);
  })();
  const expired=()=>setUser(null);
  window.addEventListener('auth:expired',expired);
  return()=>{active=false;window.removeEventListener('auth:expired',expired)};
 },[]);
 const login=async(email,password)=>{
  const {data}=await api.post('/api/auth/login',{email,password});
  sessionStorage.setItem('accessToken',data.accessToken);
  sessionStorage.setItem('currentUser',JSON.stringify(data.user));
  setUser(data.user);return data.user;
 };
 const logout=async()=>{
  try{if(sessionStorage.getItem('accessToken'))await api.post('/api/auth/logout');}
  finally{sessionStorage.removeItem('accessToken');sessionStorage.removeItem('currentUser');setUser(null);}
 };
 const value=useMemo(()=>({user,ready,login,logout}),[user,ready]);
 return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
export const useAuth=()=>useContext(AuthContext);
