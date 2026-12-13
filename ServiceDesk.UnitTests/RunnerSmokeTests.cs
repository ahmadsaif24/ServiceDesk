using ServiceDesk.Api.Models;

namespace ServiceDesk.UnitTests;

public class RunnerSmokeTests
{
    [Fact]
    public void ApiAssembly_CanResolveTicketType()
    {
        Assert.Equal("ServiceDesk.Api", typeof(Ticket).Assembly.GetName().Name);
    }
}
