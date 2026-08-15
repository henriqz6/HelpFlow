using HelpFlow.Domain;
namespace HelpFlow.Application;
public interface ISlaService { DateTime CalculateDue(TicketPriority priority,DateTime createdAt); SlaState State(Ticket ticket,DateTime now); int Hours(TicketPriority priority); }
public class SlaService:ISlaService {
    private static readonly Dictionary<TicketPriority,int> SlaHours=new(){{TicketPriority.Low,72},{TicketPriority.Medium,24},{TicketPriority.High,8},{TicketPriority.Critical,4}};
    public int Hours(TicketPriority p)=>SlaHours[p];
    public DateTime CalculateDue(TicketPriority priority,DateTime createdAt)=>createdAt.AddHours(Hours(priority));
    public SlaState State(Ticket ticket,DateTime now){if(ticket.Status is TicketStatus.Resolved or TicketStatus.Closed)return SlaState.Completed;if(now>ticket.DueAt)return SlaState.Overdue;if(ticket.DueAt-now<=TimeSpan.FromHours(Math.Max(1,Hours(ticket.Priority)*.2)))return SlaState.NearDue;return SlaState.OnTime;}
}
