using System.Net.WebSockets;
using GoEngine.modules;
using GoEngine.modules.game;

namespace GoEngine
{
    public class GameOrchestrator
    {
        private IGameService GameService;

        private IPlayerService PlayerService;

        private IPlayerSessionService PlayerSessionService;

        public GameOrchestrator(IGameService gameService, IPlayerService playerService,
            IPlayerSessionService playerSessionService)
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
            IClient? player = this.PlayerService.GetByGuid(playerIdHash);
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

        public GameSessionDTO? GetGameSessionById(Guid gameId)
        {
            IGameSession? gameSession = this.GameService.GetGameSessionById(gameId);
            return gameSession?.GetGameState();
        }

    }
}