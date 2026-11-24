using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Contracts;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Models;
namespace ServiceDesk.Api.Services;
// Constructor injection: the service receives its dependency rather than creating it.
public class TicketService(ServiceDeskDbContext db) : ITicketService
{
    private static TicketDto Map(Ticket t) => new(t.Id, t.Title, t.Description, t.Requester, t.Assignee,
        t.Status, t.Priority, t.CreatedAt, t.UpdatedAt,
        t.Comments.OrderBy(c => c.CreatedAt).Select(c => new CommentDto(c.Id,c.Author,c.Body,c.CreatedAt)).ToList());
    public async Task<List<TicketDto>> ListAsync(string? search, TicketStatus? status, CancellationToken ct)
    {
        // IQueryable builds SQL; ToListAsync executes it. No tracking for read-only results.
        IQueryable<Ticket> query = db.Tickets.AsNoTracking().Include(t => t.Comments);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Title.Contains(search) || t.Requester.Contains(search));
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        // LAB B1: replace the Where assignment with query.Where(...) without assigning it.
        return (await query.OrderByDescending(t => t.UpdatedAt).ToListAsync(ct)).Select(Map).ToList();
    }
    public async Task<TicketDto?> GetAsync(int id, CancellationToken ct)
    {
        var t = await db.Tickets.AsNoTracking().Include(x => x.Comments).SingleOrDefaultAsync(x => x.Id == id, ct);
        return t is null ? null : Map(t);
    }
    private static void Apply(Ticket t, TicketInput input)
    {
        t.Title = input.Title.Trim(); t.Description = input.Description.Trim();
        t.Requester = input.Requester.Trim(); t.Assignee = string.IsNullOrWhiteSpace(input.Assignee) ? null : input.Assignee.Trim();
        t.Priority = input.Priority; t.UpdatedAt = DateTime.UtcNow;
    }
    public async Task<TicketDto> CreateAsync(TicketInput input, CancellationToken ct)
    {
        var t = new Ticket { CreatedAt = DateTime.UtcNow, Status = TicketStatus.Open };
        Apply(t, input); db.Tickets.Add(t); await db.SaveChangesAsync(ct); return Map(t);
    }
    private Task<Ticket?> FindTracked(int id, CancellationToken ct) =>
        db.Tickets.Include(t => t.Comments).SingleOrDefaultAsync(t => t.Id == id, ct);
    public async Task<TicketDto?> UpdateAsync(int id, TicketInput input, CancellationToken ct)
    {
        var t = await FindTracked(id, ct); if (t is null) return null;
        Apply(t, input); await db.SaveChangesAsync(ct); return Map(t);
    }
    public async Task<TicketDto?> ChangeStatusAsync(int id, TicketStatus status, CancellationToken ct)
    {
        var t = await FindTracked(id, ct); if (t is null) return null;
        // Business rule: a closed ticket must be reopened before work resumes.
        if (t.Status == TicketStatus.Closed && status != TicketStatus.Open && status != TicketStatus.Closed)
            throw new InvalidOperationException("Reopen a closed ticket before changing its status.");
        t.Status = status; t.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct); return Map(t);
    }
    public async Task<TicketDto?> AddCommentAsync(int id, CommentInput input, CancellationToken ct)
    {
        var t = await FindTracked(id, ct); if (t is null) return null;
        t.Comments.Add(new TicketComment { Author = input.Author.Trim(), Body = input.Body.Trim(), CreatedAt = DateTime.UtcNow });
        t.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(ct); return Map(t);
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var t = await db.Tickets.FindAsync(new object[] { id }, ct); if (t is null) return false;
        db.Tickets.Remove(t); await db.SaveChangesAsync(ct); return true;
    }
}
