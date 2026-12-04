import React from 'react';import{render,screen,fireEvent,waitFor}from'@testing-library/react';import{MemoryRouter}from'react-router-dom';import Login from'./Login';
const mockLogin=jest.fn();
jest.mock('../context/AuthContext',()=>({useAuth:()=>({login:mockLogin})}));
jest.mock('react-router-dom',()=>({...jest.requireActual('react-router-dom'),useNavigate:()=>jest.fn()}));
test('shows a safe error when authentication fails',async()=>{mockLogin.mockRejectedValueOnce(new Error('private server detail'));render(<MemoryRouter><Login/></MemoryRouter>);fireEvent.change(screen.getByLabelText('Email'),{target:{value:'bad@example.test'}});fireEvent.change(screen.getByLabelText('Password'),{target:{value:'wrong'}});fireEvent.click(screen.getByRole('button',{name:'Sign in'}));expect(await screen.findByRole('alert')).toHaveTextContent('Unable to sign in');expect(screen.queryByText('private server detail')).not.toBeInTheDocument()});
