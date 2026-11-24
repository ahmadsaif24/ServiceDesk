import {useState,useRef,useEffect,type FormEvent} from 'react';
import {priorities,type Ticket,type TicketInput,type Priority} from '../types';
export function TicketForm({ticket,onSave,onCancel,busy}:{ticket?:Ticket;onSave:(input:TicketInput)=>Promise<void>;onCancel:()=>void;busy:boolean}){
 const [form,setForm]=useState<TicketInput>(()=>ticket?{title:ticket.title,description:ticket.description,requester:ticket.requester,assignee:ticket.assignee,priority:ticket.priority}:{title:'',description:'',requester:'',assignee:null,priority:'Medium'});
 const first=useRef<HTMLInputElement>(null);
 useEffect(()=>{first.current?.focus()},[]);
 function set<K extends keyof TicketInput>(key:K,value:TicketInput[K]){setForm(old=>({...old,[key]:value}));}
 async function submit(e:FormEvent){e.preventDefault();try{await onSave(form)}catch{/* Redux displays the server error; preserve input. */}}
 return <form onSubmit={submit} className="form"><h2>{ticket?'Edit ticket':'New ticket'}</h2>
 <label>Title<input ref={first} required maxLength={120} value={form.title} onChange={e=>set('title',e.target.value)}/></label>
 <label>Description<textarea required maxLength={2000} value={form.description} onChange={e=>set('description',e.target.value)}/></label>
 <label>Requester<input required maxLength={100} value={form.requester} onChange={e=>set('requester',e.target.value)}/></label>
 <label>Assignee<input maxLength={100} value={form.assignee??''} onChange={e=>set('assignee',e.target.value||null)}/></label>
 <label>Priority<select value={form.priority} onChange={e=>set('priority',e.target.value as Priority)}>{priorities.map(p=><option key={p}>{p}</option>)}</select></label>
 <div className="actions"><button disabled={busy}>Save ticket</button><button type="button" className="secondary" onClick={onCancel}>Cancel</button></div></form>;
}
