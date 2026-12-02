using Gatehouse.Server.Tools;
using ModelContextProtocol.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new() { Name = "gatehouse", Title = "Gatehouse", Version = "0.1.0" };
    })
    .WithHttpTransport(options =>
    {
        options.SessionMode = HttpServerSessionMode.StatefulForInitializeClients;
    })
    .WithTools<HelloTool>();

var app = builder.Build();

app.MapMcp("/mcp");

app.Run();