using System.Net.WebSockets;
using GoServer.modules.game;
using GoServer.modules.player.@interface;
using GoServer.modules.session.dto;
using GoServer.modules.session.@interface;
using GoServer.modules.session.model;



namespace GoServer.modules.session
{
    public class GameOrchestratorService
    {
        private IGameSessionService GameService;

        private IPlayerService PlayerService;

        private IClientSessionService PlayerSessionService;

        public GameOrchestratorService(IGameSessionService gameService, IPlayerService playerService,
            IClientSessionService playerSessionService)
        {
            this.GameService = gameService;
            this.PlayerService = playerService;
            this.PlayerSessionService = playerSessionService;
        }

        public ServerInfoDTO GetServerInfo()
        {
            var gameSessionCount = GameService.GetGameCount();
            var playerSessionCount = PlayerSessionService.GetSessionCount();
            var playerCount = PlayerService.GetPlayerCount();

            return new ServerInfoDTO(playerCount, playerSessionCount, gameSessionCount);
        }

        public PlayerWebSocketSession EstablishPlayerWebSocketSession(Guid playerIdHash, WebSocket webSocket, GameOptions gameOptions)
        {
            IPlayer? player = this.PlayerService.GetByGuid(playerIdHash);
            if (player == null)
            {
                throw new Exception("Could not find player by GUID " + playerIdHash);
            }
            PlayerWebSocketSession playerSession = new PlayerWebSocketSession(player, webSocket, gameOptions);
            this.PlayerSessionService.RegisterPlayerSession(playerSession);

            return playerSession;
        }

        public IGameSession? GetPlayerCurrentGameSession(Guid playerId)
        {
            return this.GameService.GetPlayerCurrentGameSession(playerId);
        }

        public GameStateDTO? GetGameState(Guid gameId)
        {
            return this.GameService.GetGameState(gameId);
        }

    }
}