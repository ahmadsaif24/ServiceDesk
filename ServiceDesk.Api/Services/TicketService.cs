
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ServiceDesk.Api.Contracts;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Models;

namespace ServiceDesk.Api.Services;

// Constructor injection: DbContext and logger are supplied by DI.
public class TicketService(
    ServiceDeskDbContext db,
    ILogger<TicketService> logger
) : ITicketService
{
    // ============================================================
    // 1. READ OPERATIONS
    // ============================================================

    public async Task<List<TicketDto>> ListAsync(
        string? search,
        TicketStatus? status,
        CancellationToken ct)
    {
        // Measure the entire service operation.
        var totalTimer = Stopwatch.StartNew();

        // Build a read-only query and include related comments.
        IQueryable<Ticket> query = db.Tickets
            .AsNoTracking()
            .Include(ticket => ticket.Comments);

        // Apply search filter when a search term is provided.
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(ticket =>
                ticket.Title.Contains(search) ||
                ticket.Requester.Contains(search)
            );
        }

        // Apply status filter when a status is provided.
        if (status.HasValue)
        {
            query = query.Where(ticket =>
                ticket.Status == status.Value
            );
        }

        // LAB B1: Remove the query assignment from a Where
        // statement and investigate why filtering stops working.

        // Configure transient fault handling for this read operation.
        var retryStrategy = new SqlServerRetryingExecutionStrategy(
            db,
            maxRetryCount: 6,
            maxRetryDelay: TimeSpan.FromSeconds(15),
            errorNumbersToAdd: null
        );

        // Preserve cancellation from the original HTTP request.
        // Also establish an overall database retrieval time budget.
        using var timeoutCts =
            CancellationTokenSource.CreateLinkedTokenSource(ct);

        timeoutCts.CancelAfter(TimeSpan.FromSeconds(90));

        // Start measuring database retrieval.
        var databaseTimer = Stopwatch.StartNew();

        var attemptCount = 0;

        List<Ticket> tickets;

        try
        {
            // Retry transient failures during database retrieval.
            tickets = await retryStrategy.ExecuteAsync(
                async token =>
                {
                    attemptCount++;

                    if (attemptCount > 1)
                    {
                        logger.LogWarning(
                            "Retrying ticket retrieval. Attempt: {Attempt}",
                            attemptCount
                        );
                    }

                    return await query
                        .OrderByDescending(ticket => ticket.UpdatedAt)
                        .ToListAsync(token);
                },
                timeoutCts.Token
            );
        }
        catch (OperationCanceledException)
            when (ct.IsCancellationRequested)
        {
            // The original HTTP request was cancelled.
            logger.LogInformation(
                "Ticket retrieval cancelled by the client."
            );

            throw;
        }
        catch (OperationCanceledException)
            when (timeoutCts.IsCancellationRequested)
        {
            // The overall database retrieval budget was exhausted.
            logger.LogWarning(
                "Ticket retrieval exceeded the time budget. " +
                "Attempts: {Attempts}, Duration: {DurationMs:F2} ms",
                attemptCount,
                databaseTimer.Elapsed.TotalMilliseconds
            );

            throw;
        }
        catch (Exception ex)
        {
            // Record retrieval failures without hiding the exception.
            logger.LogError(
                ex,
                "Ticket retrieval failed. " +
                "Attempts: {Attempts}, Duration: {DurationMs:F2} ms",
                attemptCount,
                databaseTimer.Elapsed.TotalMilliseconds
            );

            throw;
        }

        databaseTimer.Stop();

        // Start measuring entity-to-DTO mapping.
        var mappingTimer = Stopwatch.StartNew();

        // Convert database entities into response DTOs.
        var result = tickets
            .Select(Map)
            .ToList();

        mappingTimer.Stop();

        // Stop measuring the entire service operation.
        totalTimer.Stop();

        // Record performance measurements using structured logging.
        logger.LogInformation(
            "Retrieved {TicketCount} tickets. " +
            "Database: {DatabaseMs:F2} ms, " +
            "Mapping: {MappingMs:F2} ms, " +
            "Total service: {TotalMs:F2} ms, " +
            "Attempts: {Attempts}",
            tickets.Count,
            databaseTimer.Elapsed.TotalMilliseconds,
            mappingTimer.Elapsed.TotalMilliseconds,
            totalTimer.Elapsed.TotalMilliseconds,
            attemptCount
        );

        return result;
    }


    public async Task<TicketDto?> GetAsync(
        int id,
        CancellationToken ct)
    {
        var ticket = await db.Tickets
            .AsNoTracking()
            .Include(ticket => ticket.Comments)
            .SingleOrDefaultAsync(ticket => ticket.Id == id, ct);

        return ticket is null ? null : Map(ticket);
    }


    // ============================================================
    // 2. CREATE OPERATION
    // ============================================================

    public async Task<TicketDto> CreateAsync(
        TicketInput input,
        CancellationToken ct)
    {
        // Initialise a new ticket with default values.
        var ticket = new Ticket
        {
            CreatedAt = DateTime.UtcNow,
            Status = TicketStatus.Open
        };

        // Apply the supplied ticket information.
        Apply(ticket, input);

        // Register the new entity with EF Core.
        db.Tickets.Add(ticket);

        // Persist the new record to SQL Server.
        await db.SaveChangesAsync(ct);

        return Map(ticket);
    }


    // ============================================================
    // 3. UPDATE OPERATIONS
    // ============================================================

    public async Task<TicketDto?> UpdateAsync(
        int id,
        TicketInput input,
        CancellationToken ct)
    {
        var ticket = await FindTracked(id, ct);

        if (ticket is null)
        {
            return null;
        }

        Apply(ticket, input);

        await db.SaveChangesAsync(ct);

        return Map(ticket);
    }


    public async Task<TicketDto?> ChangeStatusAsync(
        int id,
        TicketStatus status,
        CancellationToken ct)
    {
        var ticket = await FindTracked(id, ct);

        if (ticket is null)
        {
            return null;
        }

        // Business rule:
        // A closed ticket must be reopened before work resumes.
        if (ticket.Status == TicketStatus.Closed &&
            status != TicketStatus.Open &&
            status != TicketStatus.Closed)
        {
            throw new InvalidOperationException(
                "Reopen a closed ticket before changing its status."
            );
        }

        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return Map(ticket);
    }


    // ============================================================
    // 4. COMMENT OPERATIONS
    // ============================================================

    public async Task<TicketDto?> AddCommentAsync(
        int id,
        CommentInput input,
        CancellationToken ct)
    {
        var ticket = await FindTracked(id, ct);

        if (ticket is null)
        {
            return null;
        }

        var comment = new TicketComment
        {
            Author = input.Author.Trim(),
            Body = input.Body.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        ticket.Comments.Add(comment);

        // Adding a comment counts as activity on the parent ticket.
        ticket.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return Map(ticket);
    }


    // ============================================================
    // 5. DELETE OPERATION
    // ============================================================

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken ct)
    {
        var ticket = await db.Tickets.FindAsync(
            new object[] { id },
            ct
        );

        if (ticket is null)
        {
            return false;
        }

        db.Tickets.Remove(ticket);

        await db.SaveChangesAsync(ct);

        return true;
    }


    // ============================================================
    // 6. PRIVATE HELPER METHODS
    // ============================================================

    // Retrieve a tracked ticket for modification.
    private Task<Ticket?> FindTracked(
        int id,
        CancellationToken ct)
    {
        return db.Tickets
            .Include(ticket => ticket.Comments)
            .SingleOrDefaultAsync(ticket => ticket.Id == id, ct);
    }


    // Apply common input fields during creation and editing.
    private static void Apply(
        Ticket ticket,
        TicketInput input)
    {
        ticket.Title = input.Title.Trim();
        ticket.Description = input.Description.Trim();
        ticket.Requester = input.Requester.Trim();

        ticket.Assignee = string.IsNullOrWhiteSpace(input.Assignee)
            ? null
            : input.Assignee.Trim();

        ticket.Priority = input.Priority;
        ticket.UpdatedAt = DateTime.UtcNow;
    }


    // Convert a Ticket entity into a TicketDto.
    private static TicketDto Map(Ticket ticket)
    {
        var comments = ticket.Comments
            .OrderBy(comment => comment.CreatedAt)
            .Select(comment => new CommentDto(
                comment.Id,
                comment.Author,
                comment.Body,
                comment.CreatedAt
            ))
            .ToList();

        return new TicketDto(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Requester,
            ticket.Assignee,
            ticket.Status,
            ticket.Priority,
            ticket.CreatedAt,
            ticket.UpdatedAt,
            comments
        );
    }
}
