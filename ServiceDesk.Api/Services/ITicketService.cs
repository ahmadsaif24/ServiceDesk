using ServiceDesk.Api.Contracts;
using ServiceDesk.Api.Models;
namespace ServiceDesk.Api.Services;
public interface ITicketService
{
    Task<List<TicketDto>> ListAsync(string? search, TicketStatus? status, CancellationToken ct);
    Task<TicketDto?> GetAsync(int id, CancellationToken ct);
    Task<TicketDto> CreateAsync(TicketInput input, CancellationToken ct);
    Task<TicketDto?> UpdateAsync(int id, TicketInput input, CancellationToken ct);
    Task<TicketDto?> ChangeStatusAsync(int id, TicketStatus status, CancellationToken ct);
    Task<TicketDto?> AddCommentAsync(int id, CommentInput input, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
