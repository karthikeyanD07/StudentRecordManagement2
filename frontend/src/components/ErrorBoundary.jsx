import React from 'react';
export default class ErrorBoundary extends React.Component{
 constructor(props){super(props);this.state={failed:false}}
 static getDerivedStateFromError(){return {failed:true}}
 render(){if(this.state.failed)return <main className="auth-shell"><section className="auth-card"><p className="eyebrow">SAFE RECOVERY</p><h1>Something went wrong.</h1><p className="muted">The page could not be displayed. Reload to try again.</p><button onClick={()=>window.location.reload()}>Reload application</button></section></main>;return this.props.children}
}
