using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Services;

namespace ServiceDesk.IntegrationTests;

public class FactoryConfigurationTests
{
    private const string LocalDbTarget = @"Server=(localdb)\ServiceDeskTests;Database=ServiceDeskTestDb";
    private const string LocalTestConnection = LocalDbTarget + ";Integrated Security=true";

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void MissingConnectionString_IsRejectedBeforeHostCreation(string? connectionString)
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => new ServiceDeskWebApplicationFactory(connectionString));

        Assert.Contains("Set SERVICEDESK_TEST_SQL_CONNECTION_STRING", error.Message);
    }

    [Theory]
    [InlineData("not a connection string")]
    [InlineData("Server=remote.example.invalid;Database=ServiceDeskTestDb;Integrated Security=true")]
    [InlineData("Server=tcp:127.0.0.1,1433;Database=ServiceDeskTestDb;Integrated Security=true")]
    [InlineData(@"Server=.\SQLEXPRESS;Database=ServiceDeskTestDb;Integrated Security=true")]
    [InlineData(@"Server=(localdb)\MSSQLLocalDB;Database=ServiceDeskTestDb;Integrated Security=true")]
    [InlineData(@"Server=(localdb)\Kentico;Database=ServiceDeskTestDb;Integrated Security=true")]
    [InlineData(@"Server=(localdb)\.\ServiceDeskTests;Database=ServiceDeskTestDb;Integrated Security=true")]
    [InlineData(@"Server=np:\\.\pipe\LOCALDB#TEST\tsql\query;Database=ServiceDeskTestDb;Integrated Security=true")]
    [InlineData(@"Server=(localdb)\ServiceDeskTests;Database=ServiceDeskDevelopment;Integrated Security=true")]
    [InlineData(LocalDbTarget)]
    [InlineData(LocalDbTarget + ";Integrated Security=false")]
    [InlineData(LocalDbTarget + ";User ID=test-login;Password=")]
    [InlineData(LocalTestConnection + ";User ID=test-login")]
    [InlineData(LocalTestConnection + ";Password=")]
    [InlineData(LocalTestConnection + ";Authentication=Sql Password")]
    [InlineData(LocalTestConnection + ";Failover Partner=remote.example.invalid")]
    [InlineData(LocalTestConnection + ";AttachDbFilename=test.mdf")]
    [InlineData(LocalTestConnection + ";User Instance=true")]
    [InlineData(LocalTestConnection + ";ApplicationIntent=ReadOnly")]
    public void InvalidConnectionString_IsRejectedBeforeHostCreation(string connectionString)
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => new ServiceDeskWebApplicationFactory(connectionString));

        Assert.Contains("SERVICEDESK_TEST_SQL_CONNECTION_STRING", error.Message);
    }

    [Fact]
    public void TestHost_UsesDedicatedLocalDbSettingsWithoutConnecting()
    {
        using var factory = new ServiceDeskWebApplicationFactory(LocalTestConnection);
        using var scope = factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<ServiceDeskDbContext>();
        var connection = context.Database.GetDbConnection();
        var settings = new SqlConnectionStringBuilder(connection.ConnectionString);

        Assert.Equal("IntegrationTest", services.GetRequiredService<IHostEnvironment>().EnvironmentName);
        Assert.IsType<TicketService>(services.GetRequiredService<ITicketService>());
        Assert.Equal("Microsoft.EntityFrameworkCore.SqlServer", context.Database.ProviderName);
        Assert.Equal(@"(localdb)\ServiceDeskTests", connection.DataSource);
        Assert.Equal("ServiceDeskTestDb", connection.Database);
        Assert.True(settings.IntegratedSecurity);
        Assert.Equal(ConnectionState.Closed, connection.State);
    }
}
