using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.Contracts;
using ServiceDesk.Api.Models;
using ServiceDesk.Api.Services;
namespace ServiceDesk.Api.Controllers;
[ApiController]
[Route("api/tickets")]
public class TicketsController(ITicketService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<List<TicketDto>>> List([FromQuery] string? search, [FromQuery] TicketStatus? status, CancellationToken ct)
        => Ok(await service.ListAsync(search, status, ct));
    [HttpGet("{id:int}")] public async Task<ActionResult<TicketDto>> Get(int id, CancellationToken ct)
    { var t = await service.GetAsync(id, ct); return t is null ? NotFound() : Ok(t); }
    [HttpPost] public async Task<ActionResult<TicketDto>> Create(TicketInput input, CancellationToken ct)
    { var t = await service.CreateAsync(input, ct); return CreatedAtAction(nameof(Get), new { id=t.Id }, t); }
    [HttpPut("{id:int}")] public async Task<ActionResult<TicketDto>> Update(int id, TicketInput input, CancellationToken ct)
    { var t = await service.UpdateAsync(id, input, ct); return t is null ? NotFound() : Ok(t); }
    [HttpPatch("{id:int}/status")] public async Task<ActionResult<TicketDto>> Status(int id, StatusInput input, CancellationToken ct)
    {
        try { var t = await service.ChangeStatusAsync(id, input.Status, ct); return t is null ? NotFound() : Ok(t); }
        catch (InvalidOperationException ex) { return Conflict(new ProblemDetails { Title = ex.Message, Status = 409 }); }
    }
    [HttpPost("{id:int}/comments")] public async Task<ActionResult<TicketDto>> Comment(int id, CommentInput input, CancellationToken ct)
    { var t = await service.AddCommentAsync(id, input, ct); return t is null ? NotFound() : Ok(t); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
