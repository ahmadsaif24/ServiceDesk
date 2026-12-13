using System.Data.Common;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ServiceDesk.Api.Data;

namespace ServiceDesk.IntegrationTests;

internal sealed class ServiceDeskWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string ConnectionVariable = "SERVICEDESK_TEST_SQL_CONNECTION_STRING";
    private const string LocalDbInstance = @"(localdb)\ServiceDeskTests";
    private const string DatabaseName = "ServiceDeskTestDb";
    private const int RequiredSettingCount = 3;

    private readonly string _connectionString;

    public ServiceDeskWebApplicationFactory()
        : this(Environment.GetEnvironmentVariable(ConnectionVariable))
    {
    }

    internal ServiceDeskWebApplicationFactory(string? connectionString)
    {
        _connectionString = ValidateConnectionString(connectionString);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTest");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ServiceDeskDbContext>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<DbContextOptions<ServiceDeskDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ServiceDeskDbContext>>();

            services.AddDbContext<ServiceDeskDbContext>(options =>
                options.UseSqlServer(_connectionString)
                    .AddInterceptors(new DatabaseAccessDisabled()));
        });
    }

    private static string ValidateConnectionString(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException($"Set {ConnectionVariable} before creating the test host.");
        }

        SqlConnectionStringBuilder settings;
        try
        {
            settings = new SqlConnectionStringBuilder(connectionString);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException($"{ConnectionVariable} is not a valid SQL Server connection string.");
        }

        // The required values contain no semicolons. Count the original settings because SqlClient drops blank values.
        var suppliedSettings = connectionString.Split(';',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (suppliedSettings.Length != RequiredSettingCount ||
            !string.Equals(settings.DataSource, LocalDbInstance, StringComparison.OrdinalIgnoreCase) ||
            settings.InitialCatalog != DatabaseName ||
            !settings.IntegratedSecurity)
        {
            throw new InvalidOperationException(
                $"{ConnectionVariable} must specify only {LocalDbInstance}, {DatabaseName}, and Windows integrated authentication.");
        }

        return settings.ConnectionString;
    }

    private sealed class DatabaseAccessDisabled : DbConnectionInterceptor
    {
        private const string Message = "Database connections are disabled in the offline test host.";

        public override InterceptionResult ConnectionOpening(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result) =>
            throw new InvalidOperationException(Message);

        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result,
            CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException(Message);
    }
}
