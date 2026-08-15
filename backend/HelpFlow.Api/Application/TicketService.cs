using HelpFlow.Domain;
using HelpFlow.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace HelpFlow.Application;
public interface ITicketService {
    Task<Ticket> Create(CreateTicketRequest input,int requesterId); Task<Ticket> Update(int id,UpdateTicketRequest input,int actorId);
    Task<TicketComment> Comment(int id,CommentRequest input,int actorId,bool staff); Task<Ticket> Reopen(int id,int requesterId); Task<Ticket> Rate(int id,RatingRequest input,int requesterId);
}
public class TicketService(HelpFlowDbContext db,ISlaService sla):ITicketService {
    public async Task<Ticket> Create(CreateTicketRequest input,int requesterId){
        if(input.Title.Trim().Length<5||input.Description.Trim().Length<10)throw new InvalidOperationException("Informe um título e uma descrição mais completos.");
        if(!await db.Categories.AnyAsync(x=>x.Id==input.CategoryId&&x.Active))throw new KeyNotFoundException("Categoria não encontrada.");
        var now=DateTime.UtcNow;var next=await db.Tickets.CountAsync()+1;var ticket=new Ticket{PublicNumber=$"HF-{now:yyyy}-{next:D5}",Title=input.Title.Trim(),Description=input.Description.Trim(),CategoryId=input.CategoryId,Priority=input.Priority,RequesterId=requesterId,CreatedAt=now,UpdatedAt=now,DueAt=sla.CalculateDue(input.Priority,now)};
        db.Tickets.Add(ticket);await db.SaveChangesAsync();db.History.Add(new TicketHistory{TicketId=ticket.Id,ActorId=requesterId,Field="Status",NewValue=TicketStatus.Open.ToString()});await db.SaveChangesAsync();return ticket;
    }
    public async Task<Ticket> Update(int id,UpdateTicketRequest input,int actorId){
        var t=await db.Tickets.FindAsync(id)??throw new KeyNotFoundException("Chamado não encontrado.");
        if(input.Status is { } status&&status!=t.Status){var old=t.Status;t.Status=status;if(status==TicketStatus.Resolved)t.ResolvedAt=DateTime.UtcNow;if(status==TicketStatus.Closed)t.ClosedAt=DateTime.UtcNow;db.History.Add(History(t,actorId,"Status",old.ToString(),status.ToString()));}
        if(input.Priority is { } priority&&priority!=t.Priority){var old=t.Priority;t.Priority=priority;t.DueAt=sla.CalculateDue(priority,t.CreatedAt);db.History.Add(History(t,actorId,"Prioridade",old.ToString(),priority.ToString()));}
        if(input.ChangeTechnician&&input.TechnicianId!=t.TechnicianId){if(input.TechnicianId is not null&&!await db.Users.AnyAsync(x=>x.Id==input.TechnicianId&&(x.Role==UserRole.Technician||x.Role==UserRole.Administrator)&&x.Active))throw new InvalidOperationException("Técnico inválido.");var old=t.TechnicianId?.ToString()??"Sem responsável";t.TechnicianId=input.TechnicianId;db.History.Add(History(t,actorId,"Responsável",old,input.TechnicianId?.ToString()??"Sem responsável"));}
        t.UpdatedAt=DateTime.UtcNow;await db.SaveChangesAsync();return t;
    }
    public async Task<TicketComment> Comment(int id,CommentRequest input,int actorId,bool staff){var t=await db.Tickets.FindAsync(id)??throw new KeyNotFoundException("Chamado não encontrado.");if(input.Content.Trim().Length<2)throw new InvalidOperationException("Comentário muito curto.");if(input.Internal&&!staff)throw new UnauthorizedAccessException("Notas internas são exclusivas da equipe.");var c=new TicketComment{TicketId=t.Id,AuthorId=actorId,Content=input.Content.Trim(),Internal=input.Internal};db.Comments.Add(c);t.UpdatedAt=DateTime.UtcNow;await db.SaveChangesAsync();return c;}
    public async Task<Ticket> Reopen(int id,int requesterId){var t=await db.Tickets.FindAsync(id)??throw new KeyNotFoundException("Chamado não encontrado.");if(t.RequesterId!=requesterId)throw new UnauthorizedAccessException();if(t.Status is not (TicketStatus.Resolved or TicketStatus.Closed))throw new InvalidOperationException("Apenas chamados resolvidos ou fechados podem ser reabertos.");var setting=await db.Settings.FirstAsync(x=>x.Key=="ReopenDays");var limit=(t.ClosedAt??t.ResolvedAt??DateTime.MinValue).AddDays(int.Parse(setting.Value));if(DateTime.UtcNow>limit)throw new InvalidOperationException("O prazo para reabertura terminou.");var old=t.Status;t.Status=TicketStatus.Open;t.ResolvedAt=null;t.ClosedAt=null;t.UpdatedAt=DateTime.UtcNow;db.History.Add(History(t,requesterId,"Status",old.ToString(),TicketStatus.Open.ToString()));await db.SaveChangesAsync();return t;}
    public async Task<Ticket> Rate(int id,RatingRequest input,int requesterId){var t=await db.Tickets.FindAsync(id)??throw new KeyNotFoundException("Chamado não encontrado.");if(t.RequesterId!=requesterId)throw new UnauthorizedAccessException();if(t.Status!=TicketStatus.Closed)throw new InvalidOperationException("Feche o chamado antes de avaliar.");if(input.Rating is<1 or>5)throw new InvalidOperationException("A avaliação deve estar entre 1 e 5.");if(t.Rating!=null)throw new InvalidOperationException("Este chamado já foi avaliado.");t.Rating=input.Rating;t.RatingComment=input.Comment;await db.SaveChangesAsync();return t;}
    static TicketHistory History(Ticket t,int actor,string field,string? old,string value)=>new(){TicketId=t.Id,ActorId=actor,Field=field,OldValue=old,NewValue=value};
}
