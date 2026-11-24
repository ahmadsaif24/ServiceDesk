import type {Ticket} from '../types';
import {usePreferences} from '../context/Preferences';
// Props are appropriate for nearby parent-child communication.
export function TicketTable({tickets,onSelect}:{tickets:Ticket[];onSelect:(id:number)=>void}){
 const {state}=usePreferences();
 return <div className="table-wrap"><table className={state.compact?'compact':''}><thead><tr><th>ID / Subject</th><th>Priority</th><th>Status</th><th>Assignee</th></tr></thead><tbody>{tickets.map(t=><tr key={t.id}><td><button className="link" onClick={()=>onSelect(t.id)}>#{t.id} · {t.title}</button><small>{t.requester}</small></td><td><span className={'pill '+t.priority.toLowerCase()}>{t.priority}</span></td><td>{t.status}</td><td>{t.assignee??'Unassigned'}</td></tr>)}</tbody></table>{!tickets.length&&<p className="empty">No matching tickets.</p>}</div>;
}
