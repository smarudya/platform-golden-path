using HelloService.Middleware;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseApiSecurityHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => Results.Ok(new { service = "hello-service", status = "ok", message = "Hello from the golden-path sample." }))
    .WithName("Root")
    .WithOpenApi();

app.MapGet("/hello", (string? name) =>
{
    var who = string.IsNullOrWhiteSpace(name) ? "world" : name.Trim();
    if (who.Length > 100)
        return Results.Problem(statusCode: StatusCodes.Status400BadRequest, detail: "name must be at most 100 characters.");
    return Results.Ok(new { greeting = $"Hello, {who}!" });
})
.WithName("Hello")
.WithOpenApi();

app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/ready", new HealthCheckOptions { Predicate = r => r.Tags.Contains("ready") });

app.Run();

public partial class Program;
