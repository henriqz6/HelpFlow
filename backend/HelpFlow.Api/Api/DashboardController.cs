using HelpFlow.Application;
using HelpFlow.Domain;
using HelpFlow.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HelpFlow.Api;
[ApiController,Authorize,Route("api/dashboard")]
public class DashboardController(HelpFlowDbContext db,ISlaService sla):ControllerBase {
    [HttpGet]
    public async Task<IActionResult> Get(){var q=db.Tickets.AsNoTracking().Include(x=>x.Category).AsQueryable();var role=User.UserRole();if(role==UserRole.Requester.ToString())q=q.Where(x=>x.RequesterId==User.UserId());else if(role==UserRole.Technician.ToString())q=q.Where(x=>x.TechnicianId==User.UserId()||x.TechnicianId==null);var tickets=await q.ToListAsync();var active=tickets.Where(x=>x.Status is not (TicketStatus.Resolved or TicketStatus.Closed)).ToList();var now=DateTime.UtcNow;return Ok(new{total=tickets.Count,open=active.Count,resolved=tickets.Count(x=>x.Status==TicketStatus.Resolved),closed=tickets.Count(x=>x.Status==TicketStatus.Closed),unassigned=tickets.Count(x=>x.TechnicianId==null),overdue=active.Count(x=>sla.State(x,now)==SlaState.Overdue),nearDue=active.Count(x=>sla.State(x,now)==SlaState.NearDue),averageRating=tickets.Where(x=>x.Rating!=null).Select(x=>(double?)x.Rating).Average()??0,byStatus=Enum.GetValues<TicketStatus>().ToDictionary(x=>x.ToString(),x=>tickets.Count(t=>t.Status==x)),byPriority=Enum.GetValues<TicketPriority>().ToDictionary(x=>x.ToString(),x=>tickets.Count(t=>t.Priority==x)),recent=tickets.OrderByDescending(x=>x.UpdatedAt).Take(5).Select(x=>new{x.Id,x.PublicNumber,x.Title,status=x.Status.ToString(),priority=x.Priority.ToString(),x.UpdatedAt})});}
}

