using FiARouter.Api.Endpoints;
using FiARouter.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFiARouter(builder.Configuration);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", version = "0.1.0" }))
   .WithName("Health");

app.MapChatEndpoints();

app.Run();
