import React from 'react';import{render,screen}from'@testing-library/react';import ErrorBoundary from'./ErrorBoundary';
function Broken(){throw new Error('internal component details')}
test('renders a safe recovery screen after a render failure',()=>{const original=console.error;console.error=jest.fn();render(<ErrorBoundary><Broken/></ErrorBoundary>);expect(screen.getByRole('heading',{name:'Something went wrong.'})).toBeInTheDocument();expect(screen.queryByText('internal component details')).not.toBeInTheDocument();console.error=original});
