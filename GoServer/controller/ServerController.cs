
using GoServer.modules.game;
using GoServer.modules.player.dto;
using GoServer.modules.player.@interface;
using GoServer.modules.session;
using GoServer.modules.session.dto;
using GoServer.modules.session.model;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebSockets;
using System.Net.WebSockets;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GoServer.controller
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
        public async Task<ActionResult> EnterPlayerIntoLobby()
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
        public ActionResult<ServerInfoDTO> GetServerInfo()
        {
            //Get info on the server
            return Ok(this.GameOrchestrator.GetServerInfo());
        }

        
        

        [HttpPost("register-player")]
        public ActionResult<NewPlayerDTO> RegisterNewPlayer([FromBody] RegisterNewPlayerDTO player)
        {
            try {
                // the NewPlayerDTO contains the player id
               NewPlayerDTO newPlayerDTO = this.PlayerService.RegisterPlayer(player.Name);
               return Ok(newPlayerDTO);
            } catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }

        [HttpGet("game/{id}")]
        public ActionResult<GameStateDTO> GetGameSessionById([FromQuery(Name = "id")]  string id)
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
