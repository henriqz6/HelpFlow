using HelpFlow.Domain;
using Microsoft.EntityFrameworkCore;
namespace HelpFlow.Infrastructure;
public class HelpFlowDbContext(DbContextOptions<HelpFlowDbContext> options):DbContext(options) {
    public DbSet<User> Users=>Set<User>(); public DbSet<Category> Categories=>Set<Category>(); public DbSet<Team> Teams=>Set<Team>();
    public DbSet<Ticket> Tickets=>Set<Ticket>(); public DbSet<TicketComment> Comments=>Set<TicketComment>(); public DbSet<TicketHistory> History=>Set<TicketHistory>();
    public DbSet<TicketAttachment> Attachments=>Set<TicketAttachment>(); public DbSet<AppSetting> Settings=>Set<AppSetting>();
    protected override void OnModelCreating(ModelBuilder b){
        b.Entity<User>().HasIndex(x=>x.Email).IsUnique(); b.Entity<Ticket>().HasIndex(x=>x.PublicNumber).IsUnique(); b.Entity<AppSetting>().HasIndex(x=>x.Key).IsUnique();
        b.Entity<Ticket>().HasOne(x=>x.Requester).WithMany().HasForeignKey(x=>x.RequesterId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Ticket>().HasOne(x=>x.Technician).WithMany().HasForeignKey(x=>x.TechnicianId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<TicketComment>().HasOne(x=>x.Author).WithMany().HasForeignKey(x=>x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<TicketHistory>().HasOne(x=>x.Actor).WithMany().HasForeignKey(x=>x.ActorId).OnDelete(DeleteBehavior.Restrict);
    }
}

