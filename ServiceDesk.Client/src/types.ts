export const statuses = ['Open','InProgress','Resolved','Closed'] as const;
export const priorities = ['Low','Medium','High','Critical'] as const;
export type Status = typeof statuses[number];
export type Priority = typeof priorities[number];
export interface TicketInput {title:string;description:string;requester:string;assignee:string|null;priority:Priority}
export interface Comment {id:number;author:string;body:string;createdAt:string}
export interface Ticket extends TicketInput {id:number;status:Status;createdAt:string;updatedAt:string;comments:Comment[]}
