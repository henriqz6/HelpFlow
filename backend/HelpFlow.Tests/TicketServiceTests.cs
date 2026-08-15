using HelpFlow.Application;
using HelpFlow.Domain;
using HelpFlow.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
namespace HelpFlow.Tests;
public class TicketServiceTests:IDisposable {
    readonly SqliteConnection connection=new("DataSource=:memory:");readonly HelpFlowDbContext db;readonly TicketService service;
    public TicketServiceTests(){connection.Open();var options=new DbContextOptionsBuilder<HelpFlowDbContext>().UseSqlite(connection).Options;db=new HelpFlowDbContext(options);db.Database.EnsureCreated();db.Users.AddRange(new User{Id=1,Name="Pessoa",Email="pessoa@test.com",PasswordHash="hash",Role=UserRole.Requester},new User{Id=2,Name="Técnico",Email="tecnico@test.com",PasswordHash="hash",Role=UserRole.Technician});db.Categories.Add(new Category{Id=1,Name="Software",Description="Programas"});db.Settings.Add(new AppSetting{Key="ReopenDays",Value="7"});db.SaveChanges();service=new TicketService(db,new SlaService());}
    [Fact] public async Task CreatesTicketWithPublicNumberAndHistory(){var ticket=await service.Create(new("Sistema não abre","O sistema apresenta erro ao iniciar.",1,TicketPriority.High),1);Assert.StartsWith("HF-",ticket.PublicNumber);Assert.Equal(TicketStatus.Open,ticket.Status);Assert.Single(db.History);}
    [Fact] public async Task UpdatesStatusAndKeepsImmutableHistory(){var ticket=await service.Create(new("Sistema não abre","O sistema apresenta erro ao iniciar.",1,TicketPriority.High),1);await service.Update(ticket.Id,new(TicketStatus.InProgress,null,null),1);Assert.Equal(TicketStatus.InProgress,ticket.Status);Assert.Equal(2,db.History.Count());Assert.Contains(db.History,x=>x.OldValue=="Open"&&x.NewValue=="InProgress");}
    [Fact] public async Task RejectsInternalNoteFromRequester(){var ticket=await service.Create(new("Sistema não abre","O sistema apresenta erro ao iniciar.",1,TicketPriority.High),1);await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>service.Comment(ticket.Id,new("Nota secreta",true),1,false));}
    [Fact] public async Task StatusUpdateDoesNotRemoveAssignedTechnician(){var ticket=await service.Create(new("Sistema não abre","O sistema apresenta erro ao iniciar.",1,TicketPriority.High),1);await service.Update(ticket.Id,new(null,null,2,true),2);await service.Update(ticket.Id,new(TicketStatus.InProgress,null),2);Assert.Equal(2,ticket.TechnicianId);}
    public void Dispose(){db.Dispose();connection.Dispose();GC.SuppressFinalize(this);}
}
