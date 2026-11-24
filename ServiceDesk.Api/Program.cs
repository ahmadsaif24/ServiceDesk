using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Services;

var builder = WebApplication.CreateBuilder(args);
// Scoped: one DbContext and service instance per HTTP request.
builder.Services.AddDbContext<ServiceDeskDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ServiceDesk")));
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
var app = builder.Build();
// Unexpected exceptions become standard ProblemDetails responses.
app.UseExceptionHandler();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapFallback("/api/{**path}", (HttpContext context) => { context.Response.StatusCode = 404; return Task.CompletedTask; });
app.MapFallbackToFile("index.html");
app.Run();
