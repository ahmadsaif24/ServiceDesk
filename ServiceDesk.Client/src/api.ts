import axios from 'axios';
import type { Ticket, TicketInput, Status } from './types';
// Relative URL works in Vite (proxy) and in ASP.NET's static-file host.
const http = axios.create({baseURL:'/api/tickets',timeout:15000});
export const api = {
 list: async () => (await http.get<Ticket[]>('')).data,
 create: async (input:TicketInput) => (await http.post<Ticket>('',input)).data,
 update: async (id:number,input:TicketInput) => (await http.put<Ticket>(`/${id}`,input)).data,
 status: async (id:number,status:Status) => (await http.patch<Ticket>(`/${id}/status`,{status})).data,
 comment: async (id:number,author:string,body:string) => (await http.post<Ticket>(`/${id}/comments`,{author,body})).data,
 remove: async (id:number) => {await http.delete(`/${id}`);return id;}
};
export function errorMessage(e:unknown):string {
 if(axios.isAxiosError(e)) return e.response?.data?.title ?? e.message;
 return e instanceof Error ? e.message : 'Unexpected error';
}
