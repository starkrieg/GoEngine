
using GoEngine.modules.game;
using GoEngine.modules.player.dto;
using GoEngine.modules.player.@interface;
using GoEngine.modules.session;
using GoEngine.modules.session.dto;
using GoEngine.modules.session.model;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebSockets;
using System.Net.WebSockets;
using System.Text;

namespace GoEngine.controller
{
    [ApiController]
    [Route("api/go")]
    public class ServerController : ControllerBase
    {

        private readonly GameOrchestratorService GameOrchestrator;

        private readonly IPlayerService PlayerService;

        public ServerController(GameOrchestratorService gameOrchestrator, IPlayerService playerService)
        {
            this.GameOrchestrator = gameOrchestrator;
            this.PlayerService = playerService;
        }

        [HttpPost("enter-lobby")]
        public async Task<IActionResult> EnterPlayerIntoLobby()
        {
            // TODO - implement input via post body
            var playerIdHash = Guid.Empty;
            var gameOptions = new GameOptions(5);
        
            //TODO - get game options from request body
            //if there is config to play with a specific bot, then it should also start the game
            //if no game options, then use a default setting

            if (!HttpContext.WebSockets.IsWebSocketRequest)
            {
                return StatusCode(400, "Invalid Websocket request");
            }

            // beyond here, IsWebSocketRequest
        
            using var webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();

            PlayerWebSocketSession playerSession = GameOrchestrator.EstablishPlayerWebSocketSession(playerIdHash, webSocket, gameOptions);

            //handling a session means being inside a loop while the connection is open
            await playerSession.HandleSession();

            return Ok();
        }
    

        // GET: api/go/info
        [HttpGet("info")]
        public IActionResult GetServerInfo()
        {
            //Get info on the server
            return Ok(this.GameOrchestrator.GetServerInfo());
        }

        public record RegisterNewPlayerDTO(string name)
        {
            public readonly string name = name;
        }

        [HttpPost("register-player")]
        public IActionResult RegisterNewPlayer([FromQuery] RegisterNewPlayerDTO player)
        {
            //get player data from body
            //return DTO on the created player, with the player id
            if (player == null || string.IsNullOrEmpty(player.name))
            {
                return BadRequest(new { message = "Cannot register an empty player!" });
            }
            try {
                // the NewPlayerDTO contains the player id
               NewPlayerDTO newPlayerDTO = this.PlayerService.RegisterPlayer(player.name);
               return Ok(newPlayerDTO);
            } catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }

        [HttpGet("game/{id}")]
        public IActionResult GetGameSessionById([FromQuery(Name = "id")]  string id)
        {
        
            try {
                Guid gameId = Guid.Parse(id);
                // TODO - improve this abstraction
                GameStateDTO? gameStateDTO = GameOrchestrator.GetGameState(gameId);

                if (gameStateDTO == null)
                {
                    return NotFound();
                }

                return Ok(gameStateDTO);
            } catch (ArgumentNullException e)
            {
                // bad guid input
                Console.WriteLine("Error when parsing Guid: " + e.Message + "\n" + e.StackTrace);
                return BadRequest(new { message = "Could not recognize game id" } );
            } catch (FormatException e)
            {
                // bad guid input
                Console.WriteLine("Error when parsing Guid: " + e.Message + "\n" + e.StackTrace);
                return BadRequest(new { message = "Could not recognize game id" } );
            } catch (Exception e)
            {
                // unknown error
                Console.WriteLine("Error unknown: " + e.Message + "\n" + e.StackTrace);
                return BadRequest(new { message = "Malformed request" } );
            }
        }

        // TODO - Maybe a version of GetGameSessionById that only returns the GameDTO ?

    }

}
