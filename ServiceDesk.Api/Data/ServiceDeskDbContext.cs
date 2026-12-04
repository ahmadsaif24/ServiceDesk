using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Models;

namespace ServiceDesk.Api.Data;

public class ServiceDeskDbContext(
    DbContextOptions<ServiceDeskDbContext> options)
    : DbContext(options)
{
    // Database entity sets
    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<TicketComment> Comments => Set<TicketComment>();

    // Database model configuration
    protected override void OnModelCreating(ModelBuilder b)
    {
        // Enum configuration
        b.Entity<Ticket>()
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        b.Entity<Ticket>()
            .Property(x => x.Priority)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Index configuration
        b.Entity<Ticket>()
            .HasIndex(x => x.Status);

        // Relationship configuration
        b.Entity<TicketComment>()
            .HasOne(x => x.Ticket)
            .WithMany(x => x.Comments)
            .HasForeignKey(x => x.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed data
        var date = new DateTime(
            2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        b.Entity<Ticket>().HasData(
            new Ticket
            {
                Id = 1,
                Title = "Cannot access CRM",
                Description = "User receives access denied.",
                Requester = "Jordan Lee",
                Priority = Priority.High,
                Status = TicketStatus.Open,
                CreatedAt = date,
                UpdatedAt = date
            },
            new Ticket
            {
                Id = 2,
                Title = "Invoice report totals incorrect",
                Description = "Compare report totals with source records.",
                Requester = "Sam Taylor",
                Assignee = "Alex",
                Priority = Priority.Medium,
                Status = TicketStatus.InProgress,
                CreatedAt = date,
                UpdatedAt = date
            },
            new Ticket
            {
                Id = 3,
                Title = "Printer connection restored",
                Description = "Network printer reconnected.",
                Requester = "Casey Morgan",
                Assignee = "Alex",
                Priority = Priority.Low,
                Status = TicketStatus.Resolved,
                CreatedAt = date,
                UpdatedAt = date
            }
        );
    }
}