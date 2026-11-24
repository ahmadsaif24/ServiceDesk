import {useEffect,useMemo,useState} from 'react';
import {useAppDispatch,useAppSelector} from './store';
import {loadTickets,saveTicket,clearError} from './features/tickets';
import {usePreferences} from './context/Preferences';
import {useDebounce} from './hooks/useDebounce';
import {TicketTable} from './components/TicketTable';
import {TicketForm} from './components/TicketForm';
import {TicketDetail} from './components/TicketDetail';
import {statuses,type Status,type TicketInput} from './types';
export default function App(){
 const dispatch=useAppDispatch();const {items,busy,error}=useAppSelector(s=>s.tickets);
 const {state,dispatch:prefDispatch}=usePreferences();
 const [search,setSearch]=useState('');const [filter,setFilter]=useState<Status|'All'>('All');
 const [selected,setSelected]=useState<number|null>(null);const [mode,setMode]=useState<'detail'|'new'|'edit'>('detail');
 const debounced=useDebounce(search);
 // Effect synchronizes the UI with the API when the component mounts.
 useEffect(()=>{void dispatch(loadTickets())},[dispatch]);
 // Derived data: do not maintain a second copy of filtered tickets in state.
 const visible=useMemo(()=>items.filter(t=>(filter==='All'||t.status===filter)&&`${t.title} ${t.requester}`.toLowerCase().includes(debounced.toLowerCase())).sort((a,b)=>b.updatedAt.localeCompare(a.updatedAt)),[items,filter,debounced]);
 const totals=useMemo(()=>statuses.map(s=>({status:s,count:items.filter(t=>t.status===s).length})),[items]);
 const ticket=items.find(t=>t.id===selected);
 async function save(input:TicketInput){const result=await dispatch(saveTicket({id:mode==='edit'?selected??undefined:undefined,input})).unwrap();setSelected(result.id);setMode('detail');}
 return <><header><div><span className="eyebrow">OPERATIONS / IT SUPPORT</span><h1>Service Desk</h1><p>Manage requests, priorities and ticket activity.</p></div><div className="prefs"><label>Current agent<input value={state.agent} maxLength={100} onChange={e=>prefDispatch({type:'agent',value:e.target.value})}/></label><label className="check"><input type="checkbox" checked={state.compact} onChange={()=>prefDispatch({type:'toggleCompact'})}/> Compact view</label></div></header>
 <main><div className="stats">{totals.map(t=><button className={'stat '+(filter===t.status?'active':'')} key={t.status} onClick={()=>setFilter(filter===t.status?'All':t.status)}><span>{t.status==='InProgress'?'In progress':t.status}</span><strong>{t.count}</strong></button>)}</div>
 {error&&<div role="alert" className="error">{error}<button className="secondary" onClick={()=>dispatch(clearError())}>Dismiss</button></div>}
 <section className="workspace"><div className="queue"><div className="toolbar"><h2>Ticket queue</h2><button disabled={busy} onClick={()=>{setMode('new');setSelected(null)}}>+ New ticket</button></div><div className="filters"><input aria-label="Search tickets" placeholder="Search title or requester" value={search} onChange={e=>setSearch(e.target.value)}/><select aria-label="Status filter" value={filter} onChange={e=>setFilter(e.target.value as Status|'All')}><option>All</option>{statuses.map(s=><option key={s}>{s}</option>)}</select><button disabled={busy} className="secondary" onClick={()=>dispatch(loadTickets())}>Refresh</button></div>{busy&&<p role="status">Working…</p>}<TicketTable tickets={visible} onSelect={id=>{setSelected(id);setMode('detail')}}/></div>
 <aside>{mode==='new'||(mode==='edit'&&ticket)?<TicketForm key={mode+'-'+selected} ticket={mode==='edit'?ticket:undefined} onSave={save} onCancel={()=>setMode('detail')} busy={busy}/>:ticket?<TicketDetail key={ticket.id} ticket={ticket} onEdit={()=>setMode('edit')} onClose={()=>setSelected(null)}/>:<div className="empty"><h2>Ticket details</h2><p>Select a request to view its activity, or create a new ticket.</p></div>}</aside></section></main></>;
}
