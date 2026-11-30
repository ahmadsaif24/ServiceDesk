
using System.ComponentModel.DataAnnotations;
using ServiceDesk.Api.Models;

namespace ServiceDesk.Api.Contracts;


// ============================================================
// 1. REQUEST DTOs
// ============================================================

// Input used when creating or updating a ticket.
public record TicketInput(
    [Required]
    [StringLength(120)]
    string Title,

    [Required]
    [StringLength(2000)]
    string Description,

    [Required]
    [StringLength(100)]
    string Requester,

    [StringLength(100)]
    string? Assignee,

    [EnumDataType(typeof(Priority))]
    Priority Priority
);


// Input used when changing a ticket's status.
public record StatusInput(
    [EnumDataType(typeof(TicketStatus))]
    TicketStatus Status
);


// Input used when adding a comment to a ticket.
public record CommentInput(
    [Required]
    [StringLength(100)]
    string Author,

    [Required]
    [StringLength(1000)]
    string Body
);


// ============================================================
// 2. RESPONSE DTOs
// ============================================================

// Represents a comment returned by the API.
public record CommentDto(
    int Id,
    string Author,
    string Body,
    DateTime CreatedAt
);


// Represents a ticket and its associated comments.
// Exposes the public API contract without exposing EF entities.
public record TicketDto(
    int Id,
    string Title,
    string Description,
    string Requester,
    string? Assignee,
    TicketStatus Status,
    Priority Priority,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<CommentDto> Comments
);
