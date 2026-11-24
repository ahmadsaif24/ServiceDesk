using System.ComponentModel.DataAnnotations;
using ServiceDesk.Api.Models;
namespace ServiceDesk.Api.Contracts;
// DTOs describe the public API without exposing EF navigation properties.
public record TicketInput(
    [Required, StringLength(120)] string Title,
    [Required, StringLength(2000)] string Description,
    [Required, StringLength(100)] string Requester,
    [StringLength(100)] string? Assignee,
    [EnumDataType(typeof(Priority))] Priority Priority);
public record StatusInput([EnumDataType(typeof(TicketStatus))] TicketStatus Status);
public record CommentInput([Required, StringLength(100)] string Author, [Required, StringLength(1000)] string Body);
public record CommentDto(int Id, string Author, string Body, DateTime CreatedAt);
public record TicketDto(int Id, string Title, string Description, string Requester, string? Assignee,
    TicketStatus Status, Priority Priority, DateTime CreatedAt, DateTime UpdatedAt, List<CommentDto> Comments);
