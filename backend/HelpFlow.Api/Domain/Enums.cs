namespace HelpFlow.Domain;
public enum UserRole { Requester, Technician, Administrator }
public enum TicketStatus { Open, Triage, InProgress, WaitingUser, Resolved, Closed }
public enum TicketPriority { Low, Medium, High, Critical }
public enum SlaState { OnTime, NearDue, Overdue, Completed }

