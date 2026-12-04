import React from 'react';import {Navigate} from 'react-router-dom';import {useAuth} from '../context/AuthContext';
export default function ProtectedRoute({children,role}){const {user,ready}=useAuth();if(!ready)return <p role="status">Loading session…</p>;if(!user)return <Navigate to="/login" replace/>;if(role&&user.designation!==role)return <Navigate to="/forbidden" replace/>;return children;}
