
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.Contracts;
using ServiceDesk.Api.Models;
using ServiceDesk.Api.Services;

namespace ServiceDesk.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController(ITicketService service) : ControllerBase
{
    // GET: api/tickets
    [HttpGet]
    public async Task<ActionResult<List<TicketDto>>> List(
        [FromQuery] string? search,
        [FromQuery] TicketStatus? status,
        CancellationToken ct)
    {
        var tickets = await service.ListAsync(search, status, ct);

        return Ok(tickets);
    }


    // GET: api/tickets/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDto>> Get(
        int id,
        CancellationToken ct)
    {
        var ticket = await service.GetAsync(id, ct);

        return ticket is null ? NotFound() : Ok(ticket);
    }


    // POST: api/tickets
    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create(
        TicketInput input,
        CancellationToken ct)
    {
        var ticket = await service.CreateAsync(input, ct);

        return CreatedAtAction(
            nameof(Get),
            new { id = ticket.Id },
            ticket
        );
    }


    // PUT: api/tickets/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TicketDto>> Update(
        int id,
        TicketInput input,
        CancellationToken ct)
    {
        var ticket = await service.UpdateAsync(id, input, ct);

        return ticket is null ? NotFound() : Ok(ticket);
    }


    // PATCH: api/tickets/5/status
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TicketDto>> Status(
        int id,
        StatusInput input,
        CancellationToken ct)
    {
        try
        {
            var ticket = await service.ChangeStatusAsync(
                id,
                input.Status,
                ct
            );

            return ticket is null ? NotFound() : Ok(ticket);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = ex.Message,
                Status = 409
            });
        }
    }


    // POST: api/tickets/5/comments
    [HttpPost("{id:int}/comments")]
    public async Task<ActionResult<TicketDto>> Comment(
        int id,
        CommentInput input,
        CancellationToken ct)
    {
        var ticket = await service.AddCommentAsync(id, input, ct);

        return ticket is null ? NotFound() : Ok(ticket);
    }


    // DELETE: api/tickets/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken ct)
    {
        var deleted = await service.DeleteAsync(id, ct);

        return deleted ? NoContent() : NotFound();
    }
}
