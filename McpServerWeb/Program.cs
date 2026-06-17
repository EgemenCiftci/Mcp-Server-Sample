using McpServerWeb.Tools;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

builder.Services.AddScoped<WeatherTools>();

WebApplication app = builder.Build();

app.MapMcp("/mcp");

await app.RunAsync();
