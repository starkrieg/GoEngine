using GoServer;
using GoServer.modules.player;
using GoServer.modules.player.@interface;
using GoServer.modules.session;
using GoServer.modules.session.@interface;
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

app.UseCors(options => {
    options.WithOrigins("*");
    options.AllowAnyHeader();
    options.AllowAnyMethod();
});

app.Run();