namespace HelpFlow.Domain;
public class User {
    public int Id { get; set; } public string Name { get; set; }=""; public string Email { get; set; }="";
    public string PasswordHash { get; set; }=""; public UserRole Role { get; set; } public bool Active { get; set; }=true;
    public int? TeamId { get; set; } public Team? Team { get; set; } public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
}
public class Category { public int Id { get; set; } public string Name { get; set; }=""; public string Description { get; set; }=""; public bool Active { get; set; }=true; }
public class Team { public int Id { get; set; } public string Name { get; set; }=""; public string Description { get; set; }=""; public bool Active { get; set; }=true; }
public class Ticket {
    public int Id { get; set; } public string PublicNumber { get; set; }=""; public string Title { get; set; }=""; public string Description { get; set; }="";
    public TicketPriority Priority { get; set; } public TicketStatus Status { get; set; }=TicketStatus.Open;
    public int CategoryId { get; set; } public Category Category { get; set; }=null!; public int RequesterId { get; set; } public User Requester { get; set; }=null!;
    public int? TechnicianId { get; set; } public User? Technician { get; set; } public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }=DateTime.UtcNow; public DateTime DueAt { get; set; } public DateTime? ResolvedAt { get; set; } public DateTime? ClosedAt { get; set; }
    public int? Rating { get; set; } public string? RatingComment { get; set; }
    public List<TicketComment> Comments { get; set; }=[]; public List<TicketHistory> History { get; set; }=[]; public List<TicketAttachment> Attachments { get; set; }=[];
}
public class TicketComment { public int Id { get; set; } public int TicketId { get; set; } public Ticket Ticket { get; set; }=null!; public int AuthorId { get; set; } public User Author { get; set; }=null!; public string Content { get; set; }=""; public bool Internal { get; set; } public DateTime CreatedAt { get; set; }=DateTime.UtcNow; }
public class TicketHistory { public int Id { get; set; } public int TicketId { get; set; } public Ticket Ticket { get; set; }=null!; public int ActorId { get; set; } public User Actor { get; set; }=null!; public string Field { get; set; }=""; public string? OldValue { get; set; } public string NewValue { get; set; }=""; public DateTime CreatedAt { get; set; }=DateTime.UtcNow; }
public class TicketAttachment { public int Id { get; set; } public int TicketId { get; set; } public Ticket Ticket { get; set; }=null!; public string OriginalName { get; set; }=""; public string StoredName { get; set; }=""; public string ContentType { get; set; }=""; public long Size { get; set; } public int UploadedById { get; set; } public DateTime CreatedAt { get; set; }=DateTime.UtcNow; }
public class AppSetting { public int Id { get; set; } public string Key { get; set; }=""; public string Value { get; set; }=""; }

