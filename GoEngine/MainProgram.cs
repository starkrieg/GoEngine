using GoEngine;
using GoEngine.modules.player;
using GoEngine.modules.player.@interface;
using GoEngine.modules.session;
using GoEngine.modules.session.@interface;
using Microsoft.AspNetCore.WebSockets;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add API controllers
builder.Services.AddControllers();

// Add services
#if DEBUG
builder.Logging.AddDebug();
#endif

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddWebSockets(options => { });

builder.Services.AddSingleton<IPlayerService, PlayerService>();
builder.Services.AddSingleton<IClientSessionService, ClientSessionService>();
builder.Services.AddSingleton<IGameSessionService, GameSessionService>();
builder.Services.AddSingleton<GameOrchestratorService>();

var app = builder.Build();

builder.WebHost.UseUrls(
    "http://localhost:8080", 
    "https://+:7000"); // Use http://* for all IPs

app.UseRouting();

app.MapControllers();

app.Run();