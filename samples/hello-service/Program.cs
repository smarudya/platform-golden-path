var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
    return Results.Ok(new { greeting = $"Hello, {who}!" });
})
.WithName("Hello")
.WithOpenApi();

app.MapHealthChecks("/health");

app.Run();

public partial class Program;