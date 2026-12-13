using ServiceDesk.Api.Models;
using ServiceDesk.Api.Services;

namespace ServiceDesk.UnitTests;

public class TicketStatusRulesTests
{
    // Arrange
    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.Open, true)]
    [InlineData(TicketStatus.Open, TicketStatus.InProgress, true)]
    [InlineData(TicketStatus.Open, TicketStatus.Resolved, true)]
    [InlineData(TicketStatus.Open, TicketStatus.Closed, true)]

    [InlineData(TicketStatus.InProgress, TicketStatus.Open, true)]
    [InlineData(TicketStatus.InProgress, TicketStatus.InProgress, true)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Resolved, true)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Closed, true)]

    [InlineData(TicketStatus.Resolved, TicketStatus.Open, true)]
    [InlineData(TicketStatus.Resolved, TicketStatus.InProgress, true)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Resolved, true)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Closed, true)]

    [InlineData(TicketStatus.Closed, TicketStatus.Open, true)]
    [InlineData(TicketStatus.Closed, TicketStatus.InProgress, false)]
    [InlineData(TicketStatus.Closed, TicketStatus.Resolved, false)]
    [InlineData(TicketStatus.Closed, TicketStatus.Closed, true)]
    public void CanTransition_ReturnsExpectedResult(
        TicketStatus current,
        TicketStatus requested,
        bool expected)
    {
        // Act
        var result = TicketStatusRules.CanTransition(current, requested);

        // Assert
        Assert.Equal(expected, result);
    }
}
