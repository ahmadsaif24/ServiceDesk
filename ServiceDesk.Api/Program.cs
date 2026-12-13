
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Services;


// ============================================================
// 1. APPLICATION BUILDER
// ============================================================

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 2. SERVICE REGISTRATION
// ============================================================

// Configure Entity Framework Core to use SQL Server.
// The connection string is retrieved from application configuration.
builder.Services.AddDbContext<ServiceDeskDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ServiceDesk")
    );
});


// Register TicketService as the implementation of ITicketService.
// Scoped lifetime: one instance per HTTP request scope.
builder.Services.AddScoped<ITicketService, TicketService>();


// Register API controllers and configure JSON serialization.
// Enum values are represented as strings instead of integers.
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(
                allowIntegerValues: false
            )
        );
    });


// Register standardized HTTP error response services.
builder.Services.AddProblemDetails();


// Register OpenAPI documentation services.
builder.Services.AddOpenApi();


// ============================================================
// 3. BUILD THE APPLICATION
// ============================================================

var app = builder.Build();


// ============================================================
// 4. HTTP REQUEST PIPELINE
// ============================================================

// Handle unexpected exceptions and generate error responses.
app.UseExceptionHandler();



// Expose OpenAPI documentation in the Development environment.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


// Serve default documents, such as index.html.
app.UseDefaultFiles();


// Serve static frontend files from wwwroot.
app.UseStaticFiles();

// ============================================================
// 5. ENDPOINT MAPPING
// ============================================================

// Register API controller endpoints.
app.MapControllers();


// Return HTTP 404 for unmatched API routes.
// Prevent invalid API requests from receiving the React application.
app.MapFallback("/api/{**path}", (HttpContext context) =>
{
    context.Response.StatusCode = StatusCodes.Status404NotFound;

    return Task.CompletedTask;
});


// Serve the React application for unmatched frontend file-free routes.
app.MapFallbackToFile("index.html");


// ============================================================
// 6. START THE APPLICATION
// ============================================================

app.Run();

public partial class Program { }
