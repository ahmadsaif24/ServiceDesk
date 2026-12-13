using ServiceDesk.Api.Models;

namespace ServiceDesk.Api.Services;

public static class TicketStatusRules
{
    public static bool CanTransition(TicketStatus current, TicketStatus requested)
    {
        return current != TicketStatus.Closed ||
               requested == TicketStatus.Open ||
               requested == TicketStatus.Closed;
    }
}
