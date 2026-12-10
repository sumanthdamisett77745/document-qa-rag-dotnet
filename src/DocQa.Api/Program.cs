var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new HealthResponse("healthy")))
    .WithName("GetHealth");

app.Run();

public record HealthResponse(string Status);

// Exposes the implicit Program class so WebApplicationFactory<Program> can host the app in tests.
public partial class Program;
