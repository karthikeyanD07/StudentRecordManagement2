import React,{useEffect,useRef,useState} from 'react';
import api from '../services/api';
import {useAuth} from '../context/AuthContext';
import {DashboardShell} from './Student';

export default function Teacher(){
 const {user,logout}=useAuth();
 const [items,setItems]=useState([]);
 const [invitations,setInvitations]=useState([]);
 const [eligible,setEligible]=useState([]);
 const [error,setError]=useState('');
 const [busy,setBusy]=useState(true);
 const [page,setPage]=useState(1);
 const [totalPages,setTotalPages]=useState(1);
 const [search,setSearch]=useState('');
 const [creating,setCreating]=useState(false);
 const [inviting,setInviting]=useState(false);
 const [invitation,setInvitation]=useState('');
 const [invitationId,setInvitationId]=useState(null);
 const [detail,setDetail]=useState(null);
 const requestRef=useRef(0);
 const [form,setForm]=useState({userAccountId:'',studentNumber:'',department:'',program:'',yearOfStudy:1});
 const load=()=>{const requestId=++requestRef.current;setBusy(true);api.get('/api/students',{params:{page,pageSize:20,search:search.trim()||undefined}}).then(r=>{if(requestId===requestRef.current){setItems(r.data.items);setTotalPages(Math.max(1,r.data.totalPages));}}).catch(()=>{if(requestId===requestRef.current)setError('Could not load student records.')}).finally(()=>{if(requestId===requestRef.current)setBusy(false)});};
 const loadEligible=()=>api.get('/api/students/eligible-accounts').then(r=>setEligible(r.data)).catch(()=>setError('Could not load eligible Student accounts.'));
 const loadInvitations=()=>api.get('/api/teacher-invitations').then(r=>setInvitations(r.data)).catch(()=>setError('Could not load invitation status.'));
 useEffect(()=>{load();return()=>{requestRef.current++}},[page,search]);
 useEffect(()=>{loadEligible();loadInvitations()},[]);
 async function create(e){e.preventDefault();if(creating)return;setCreating(true);try{await api.post('/api/students',{...form,userAccountId:Number(form.userAccountId),yearOfStudy:Number(form.yearOfStudy)});setForm({userAccountId:'',studentNumber:'',department:'',program:'',yearOfStudy:1});load();loadEligible()}catch(e){setError(e.response?.data?.detail||e.response?.data?.message||'Create failed. Check that the account is active and unlinked.')}finally{setCreating(false)}}
 async function view(x){try{const {data}=await api.get(`/api/students/${x.id}`);setDetail(data)}catch{setError('Could not load record details.')}}
 async function edit(x){const studentNumber=window.prompt('Student number',x.studentNumber);if(studentNumber===null)return;const department=window.prompt('Department',x.department);if(department===null)return;const program=window.prompt('Program',x.program);if(program===null)return;const year=Number(window.prompt('Year of study',String(x.yearOfStudy)));if(!Number.isInteger(year)||year<1||year>20){setError('Year of study must be between 1 and 20.');return;}try{await api.put(`/api/students/${x.id}`,{studentNumber,department,program,yearOfStudy:year});load()}catch{setError('Update failed.')}}
 async function remove(id){if(!window.confirm('Delete this student record? The student account will remain active.'))return;try{await api.delete(`/api/students/${id}`);load();loadEligible()}catch{setError('Delete failed.')}}
 async function revokeInvitation(id){try{await api.delete(`/api/teacher-invitations/${id}`);if(id===invitationId){setInvitation('');setInvitationId(null)}loadInvitations()}catch{setError('Invitation could not be revoked; it may already have been consumed.')}}
 async function invite(){if(inviting)return;setInviting(true);try{const {data}=await api.post('/api/teacher-invitations');setInvitation(data.invitationCode);setInvitationId(data.invitationId);loadInvitations()}catch{setError('Invitation could not be issued.')}finally{setInviting(false)}}
 return <DashboardShell title="Student management" user={user} logout={logout}>
  <div className="toolbar"><p className="muted">Manage student records and teacher invitations.</p><button className="secondary" data-testid="issue-invitation" onClick={invite} disabled={inviting}>{inviting?'Issuing…':'Issue teacher invitation'}</button></div>
  {invitation&&<p className="notice" role="status">Copy this one-time invitation now: <strong>{invitation}</strong> <button className="danger" onClick={()=>revokeInvitation(invitationId)}>Revoke invitation</button></p>}
  {error&&<p role="alert" className="error">{error}</p>}
  {detail&&<section className="panel"><button className="quiet" onClick={()=>setDetail(null)}>Close details</button><h2>{detail.name}</h2><p>{detail.email} · {detail.studentNumber} · {detail.department} · {detail.program} · Year {detail.yearOfStudy}</p></section>}
  <section className="panel"><h2>Teacher invitations</h2>{invitations.length===0?<p className="muted">No invitations issued yet.</p>:<div className="table-wrap"><table><thead><tr><th>Created</th><th>Expires</th><th>Status</th><th>Action</th></tr></thead><tbody>{invitations.map(x=>{const status=x.revokedAtUtc?'Revoked':x.consumedAtUtc?'Consumed':new Date(x.expiresAtUtc)<=new Date()?'Expired':'Pending';return <tr key={x.id}><td>{new Date(x.createdAtUtc).toLocaleString()}</td><td>{new Date(x.expiresAtUtc).toLocaleString()}</td><td>{status}</td><td>{status==='Pending'?<button className="danger" onClick={()=>revokeInvitation(x.id)}>Revoke</button>:'—'}</td></tr>})}</tbody></table></div>}</section>
  <section className="panel"><h2>Create / link a student record</h2><p className="muted small">Choose an active Student account that currently has no linked record (for example, after a record was deleted).</p>
   <form className="record-form" onSubmit={create}>
    <label>Student account<select data-testid="create-userAccountId" value={form.userAccountId} onChange={e=>setForm({...form,userAccountId:e.target.value})} required><option value="">Choose an unlinked Student account</option>{eligible.map(a=><option key={a.userAccountId} value={a.userAccountId}>{a.name} · {a.email} · ID {a.userAccountId}</option>)}</select></label>
    {['studentNumber','department','program','yearOfStudy'].map(name=><label key={name}>{({studentNumber:'Student number',department:'Department',program:'Program',yearOfStudy:'Year of study'})[name]}<input data-testid={`create-${name}`} name={name} type={name==='yearOfStudy'?'number':'text'} value={form[name]} onChange={e=>setForm({...form,[name]:e.target.value})} required/></label>)}
    <button type="submit" data-testid="create-record" disabled={!eligible.length||creating}>{creating?'Creating…':'Create record'}</button>
   </form>
  </section>
  <section className="panel"><div className="toolbar"><h2>Student records</h2><label className="search-label">Search records<input aria-label="Search student records" value={search} onChange={e=>{setSearch(e.target.value);setPage(1)}} placeholder="Name, email or student number" maxLength={100}/></label></div>{busy?<p role="status">Loading…</p>:items.length===0?<p className="muted">No student records yet.</p>:<div className="table-wrap"><table data-testid="student-records"><thead><tr><th>Name</th><th>Student number</th><th>Department</th><th>Year</th><th>Actions</th></tr></thead><tbody>{items.map(x=><tr key={x.id} data-record-id={x.id} data-user-account-id={x.userAccountId}><td>{x.name}</td><td>{x.studentNumber}</td><td>{x.department}</td><td>{x.yearOfStudy}</td><td><button className="secondary" data-testid={`view-${x.id}`} onClick={()=>view(x)}>View</button> <button className="secondary" data-testid={`edit-${x.id}`} onClick={()=>edit(x)}>Edit</button> <button className="danger" data-testid={`delete-${x.id}`} onClick={()=>remove(x.id)}>Delete</button></td></tr>)}</tbody></table></div>}<div className="toolbar pagination"><button className="secondary" onClick={()=>setPage(p=>Math.max(1,p-1))} disabled={page<=1||busy}>Previous</button><span className="muted">Page {page} of {totalPages}</span><button className="secondary" onClick={()=>setPage(p=>Math.min(totalPages,p+1))} disabled={page>=totalPages||busy}>Next</button></div></section>
 </DashboardShell>
}
