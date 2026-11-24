import {useState,type FormEvent} from 'react';
import {usePreferences} from '../context/Preferences';
import {useAppDispatch,useAppSelector} from '../store';
import {addComment,changeStatus,removeTicket} from '../features/tickets';
import {statuses,type Ticket,type Status} from '../types';
export function TicketDetail({ticket,onEdit,onClose}:{ticket:Ticket;onEdit:()=>void;onClose:()=>void}){
 const [body,setBody]=useState(''); const {state}=usePreferences();const dispatch=useAppDispatch();const busy=useAppSelector(s=>s.tickets.busy);
 async function comment(e:FormEvent){e.preventDefault();try{await dispatch(addComment({id:ticket.id,author:state.agent,body})).unwrap();setBody('')}catch{/* error shown globally */}}
 async function remove(){if(!window.confirm('Delete this ticket and its comments?'))return;try{await dispatch(removeTicket(ticket.id)).unwrap();onClose()}catch{/* error shown globally */}}
 return <section className="detail"><div className="actions"><span className="muted">Ticket #{ticket.id}</span><button className="secondary" onClick={onClose}>Close panel</button></div><h2>{ticket.title}</h2><p>{ticket.description}</p><p>Requester: {ticket.requester} · Assignee: {ticket.assignee??'Unassigned'}</p><p>Priority: {ticket.priority}</p>
 <label>Status<select disabled={busy} value={ticket.status} onChange={e=>void dispatch(changeStatus({id:ticket.id,status:e.target.value as Status}))}>{statuses.map(s=><option key={s}>{s}</option>)}</select></label>
 <div className="actions"><button disabled={busy} onClick={onEdit}>Edit</button><button disabled={busy} className="danger" onClick={remove}>Delete</button></div>
 <h3>Activity</h3>{ticket.comments.length===0&&<p className="muted">No comments yet.</p>}{ticket.comments.map(c=><article key={c.id} className="comment"><strong>{c.author}</strong><small>{new Date(c.createdAt).toLocaleString()}</small><p>{c.body}</p></article>)}
 <form onSubmit={comment}><label>Comment as {state.agent}<textarea required maxLength={1000} value={body} onChange={e=>setBody(e.target.value)}/></label><button disabled={busy||!state.agent.trim()}>Add comment</button></form></section>;
}
