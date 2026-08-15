using HelpFlow.Application;
using HelpFlow.Domain;
namespace HelpFlow.Tests;
public class SlaServiceTests {
    readonly SlaService service=new();
    [Theory][InlineData(TicketPriority.Critical,4)][InlineData(TicketPriority.High,8)][InlineData(TicketPriority.Medium,24)][InlineData(TicketPriority.Low,72)]
    public void CalculatesHoursByPriority(TicketPriority priority,int hours){var start=new DateTime(2026,8,13,12,0,0,DateTimeKind.Utc);Assert.Equal(start.AddHours(hours),service.CalculateDue(priority,start));}
    [Fact] public void MarksOverdueTicket(){var now=DateTime.UtcNow;var ticket=new Ticket{Priority=TicketPriority.High,Status=TicketStatus.InProgress,DueAt=now.AddMinutes(-1)};Assert.Equal(SlaState.Overdue,service.State(ticket,now));}
    [Fact] public void ResolvedTicketIsCompletedEvenAfterDue(){var now=DateTime.UtcNow;var ticket=new Ticket{Priority=TicketPriority.Critical,Status=TicketStatus.Resolved,DueAt=now.AddDays(-1)};Assert.Equal(SlaState.Completed,service.State(ticket,now));}
}
