using System.ComponentModel.DataAnnotations;
namespace ServiceDesk.Api.Models;
public enum TicketStatus { Open, InProgress, Resolved, Closed }
public enum Priority { Low, Medium, High, Critical }
public class Ticket
{
    public int Id { get; set; }
    [MaxLength(120)] public string Title { get; set; } = "";
    [MaxLength(2000)] public string Description { get; set; } = "";
    [MaxLength(100)] public string Requester { get; set; } = "";
    [MaxLength(100)] public string? Assignee { get; set; }
    public TicketStatus Status { get; set; }
    public Priority Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<TicketComment> Comments { get; set; } = [];
}
public class TicketComment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    [MaxLength(100)] public string Author { get; set; } = "";
    [MaxLength(1000)] public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
