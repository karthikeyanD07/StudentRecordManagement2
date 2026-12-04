import React from 'react';
import {render,screen} from '@testing-library/react';
import {MemoryRouter,Routes,Route} from 'react-router-dom';
import ProtectedRoute from './ProtectedRoute';
import {useAuth} from '../context/AuthContext';

jest.mock('../context/AuthContext',()=>({useAuth:jest.fn()}));

test('redirects a Student away from the Teacher route',()=>{
 useAuth.mockReturnValue({user:{id:1,designation:'Student'},ready:true});
 render(<MemoryRouter initialEntries={['/teacher']}><Routes><Route path="/teacher" element={<ProtectedRoute role="Teacher"><p>Teacher controls</p></ProtectedRoute>}/><Route path="/forbidden" element={<p>Forbidden workspace</p>}/></Routes></MemoryRouter>);
 expect(screen.getByText('Forbidden workspace')).toBeInTheDocument();
 expect(screen.queryByText('Teacher controls')).not.toBeInTheDocument();
});

test('allows a Teacher to see the Teacher route',()=>{
 useAuth.mockReturnValue({user:{id:2,designation:'Teacher'},ready:true});
 render(<MemoryRouter initialEntries={['/teacher']}><Routes><Route path="/teacher" element={<ProtectedRoute role="Teacher"><p>Teacher controls</p></ProtectedRoute>}/></Routes></MemoryRouter>);
 expect(screen.getByText('Teacher controls')).toBeInTheDocument();
});
