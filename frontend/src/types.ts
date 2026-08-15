export type Role='Requester'|'Technician'|'Administrator';export type Status='Open'|'Triage'|'InProgress'|'WaitingUser'|'Resolved'|'Closed';export type Priority='Low'|'Medium'|'High'|'Critical';
export interface User{id:number;name:string;email:string;role:Role;active:boolean;teamId?:number;team?:string}
export interface Ticket{id:number;publicNumber:string;title:string;description?:string;priority:Priority;status:Status;categoryId:number;category:string;requesterId:number;requester:string;technicianId?:number;technician?:string;createdAt:string;updatedAt:string;dueAt:string;resolvedAt?:string;closedAt?:string;rating?:number;ratingComment?:string;slaState:'OnTime'|'NearDue'|'Overdue'|'Completed'}
export interface Comment{id:number;content:string;internal:boolean;createdAt:string;author:{id:number;name:string;role:Role}}
export interface History{id:number;field:string;oldValue?:string;newValue:string;createdAt:string;actor:string}
export interface Attachment{id:number;originalName:string;contentType:string;size:number;createdAt:string;url:string}
export interface TicketDetail{ticket:Ticket;description:string;comments:Comment[];history:History[];attachments:Attachment[]}
export interface Page{items:Ticket[];total:number;page:number;size:number;pages:number}
export interface Category{id:number;name:string;description:string;active:boolean}export interface Team{id:number;name:string;description:string;active:boolean}
export interface Dashboard{total:number;open:number;resolved:number;closed:number;unassigned:number;overdue:number;nearDue:number;averageRating:number;byStatus:Record<string,number>;byPriority:Record<string,number>;recent:Ticket[]}
