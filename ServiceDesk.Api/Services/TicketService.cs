
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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

        // Preserve cancellation from the original HTTP request.
        // Establish an overall database retrieval time budget.
        using var timeoutCts =
            CancellationTokenSource.CreateLinkedTokenSource(ct);

        timeoutCts.CancelAfter(TimeSpan.FromSeconds(90));

        // Start measuring database retrieval.
        var databaseTimer = Stopwatch.StartNew();

        // Allow one initial attempt and up to six retries.
        const int maxAttempts = 7;

        var attemptCount = 0;

        List<Ticket> tickets;

        try
        {
            // Retry ticket retrieval when Azure SQL is
            // temporarily unavailable during resumption.
            while (true)
            {
                timeoutCts.Token.ThrowIfCancellationRequested();

                attemptCount++;

                try
                {
                    // Execute the SQL query and materialise results.
                    tickets = await query
                        .OrderByDescending(ticket => ticket.UpdatedAt)
                        .ToListAsync(timeoutCts.Token);

                    // Exit the retry loop after successful retrieval.
                    break;
                }
                catch (Exception ex) when (
                    IsDatabaseResuming(ex) &&
                    attemptCount < maxAttempts &&
                    !timeoutCts.IsCancellationRequested)
                {
                    logger.LogWarning(
                        "Azure SQL temporarily unavailable. " +
                        "Attempt {Attempt} of {MaxAttempts} failed. " +
                        "Retrying in 5 seconds. " +
                        "Elapsed: {ElapsedMs:F2} ms",
                        attemptCount,
                        maxAttempts,
                        databaseTimer.Elapsed.TotalMilliseconds
                    );

                    // Wait before attempting another connection.
                    // Cancellation prevents unnecessary waiting.
                    await Task.Delay(
                        TimeSpan.FromSeconds(5),
                        timeoutCts.Token
                    );
                }
            }
        }
        catch (OperationCanceledException)
            when (ct.IsCancellationRequested)
        {
            // The original HTTP request was cancelled.
            logger.LogInformation(
                "Ticket retrieval cancelled by the client. " +
                "Attempts: {Attempts}",
                attemptCount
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
            // Record exhausted retries or unexpected failures.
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

    // Detect Azure SQL temporary unavailability, including
    // SQL exceptions wrapped inside another exception by EF Core.
    private static bool IsDatabaseResuming(Exception exception)
    {
        Exception? current = exception;

        while (current is not null)
        {
            // Error 40613 indicates temporary database unavailability.
            if (current is SqlException sqlException &&
                sqlException.Errors
                    .Cast<SqlError>()
                    .Any(error => error.Number == 40613))
            {
                return true;
            }

            // Inspect the underlying exception.
            current = current.InnerException;
        }

        // No recognised database resume error was found.
        return false;
    }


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
