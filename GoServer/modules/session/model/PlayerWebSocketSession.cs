using System.Net.WebSockets;
using System.Text;
using Microsoft.AspNetCore.Mvc;

using GoServer.modules.session.@interface;
using GoServer.modules.client.@interface;
using GoServer.modules.player.@interface;
using GoServer.modules.game;

namespace GoServer.modules.session.model
{
    /// <summary>
    /// Player WebSocket Session
    /// A specific implementation for external client (Player) sessions using WebSocket
    /// </summary>
    public class PlayerWebSocketSession : IClientSession
    {
        private readonly IPlayer Player;

        private readonly WebSocket WebSocket;

        private volatile bool isMidMove = false;

        private IGameSession? GameSession;

        private readonly GameOptions GameOptions;

        public PlayerWebSocketSession(IPlayer player, WebSocket webSocket, GameOptions gameOptions)
        {
            this.Player = player;
            this.WebSocket = webSocket;
            this.GameOptions = gameOptions;
        }

        public async Task HandleSession()
        {
            while (this.WebSocket.State == WebSocketState.Open)
            {
                //while connection is open
                //the orchestrator is responsible for matchmaking and notifying players via the PlayerSession when game start
                //this loop must be sustained the whole time
                //afterwards, the GameSession will notify a player when another player makes a move
                
                // if a game is running
                if (this.GameSession != null && this.isMidMove == false)
                {
                    this.isMidMove = true;
                    // assume you would have already been notified if the other player made a move

                    //check if this player made a move
                    var buffer = new byte[1024 * 4];
                    var receivedData = await this.WebSocket.ReceiveAsync(new ArraySegment<byte>(), CancellationToken.None);

                    while (!receivedData.CloseStatus.HasValue)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, receivedData.Count);
                        
                        // TODO - map data as JSON > DTO to process it

                        // validate and process data
                        // check if its this player's turn or not

                        var isActionMakeMove = true;
                        var x = 0;
                        var y = 0;
                        
                        // the player session will be notified via websocket of errors/game progress
                        this.GameSession.PlayMove(GetPlayerGuid(), x, y);
                        this.isMidMove = false;
                    };

                }

            }

        }

        public async Task NotifyOfGame()
        {
            //notify about something
            //make it a standard format
            var jsonResponse = "test";
            var response = Encoding.UTF8.GetBytes(jsonResponse);
            // not necessary to wait
            // notify and move on
            // TODO - check feasibility of changing to Event / Delegate pattern
            this.WebSocket.SendAsync(response, WebSocketMessageType.Text, false, CancellationToken.None);
        }

        public IClient GetPlayer()
        {
            return this.Player;
        }

        public Guid GetPlayerGuid()
        {
            return this.Player.GetGuid();
        }

        public string GetPlayerName()
        {
            return this.Player.GetName();
        }

        public void NotifyGameStart(IGameSession gameSession)
        {
            this.GameSession = gameSession;
            this.isMidMove = false;
        }

        public void NotifyGameEnd()
        {
            this.GameSession = null;
            this.isMidMove = false;
        }

    }
}