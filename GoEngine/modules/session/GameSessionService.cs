using System.Collections.Concurrent;
using GoEngine.modules.game;
using GoEngine.modules.game.dto;
using GoEngine.modules.player.dto;
using GoEngine.modules.player.@interface;
using GoEngine.modules.session.dto;
using GoEngine.modules.session.@interface;
using GoEngine.modules.session.model;


namespace GoEngine.modules.session
{
    public class GameSessionService : IGameSessionService
    {
        private readonly object _lock_gameId = new object();

        private ConcurrentDictionary<Guid, IGameSession> _gameSessionPool = new ConcurrentDictionary<Guid, IGameSession>();

        private Guid GetNextGameId()
        {
            lock (_lock_gameId) {
                return Guid.CreateVersion7();
            }
        }

        public Guid CreateNewGame(int boardSize, IClientSession player1, IClientSession player2)
        {
            var gameOptions = new GameOptions(boardSize);
            IGameSession game = new GameSession(GetNextGameId(), player1, player2, gameOptions);
            _gameSessionPool.TryAdd(game.GetGuid() , game);
            return game.GetGuid();
        }

        public Dictionary<string, int> GetScoresInGame(IGameSession game)
        {
            // Scores accessors are not exposed on Game/Player yet; return empty placeholder
            return new Dictionary<string, int>();
        }

        public PlayerDTO GetWhoPlaysNow(IGameSession game)
        {
            IClientSession clientSession = game.GetWhoPlaysNow();
            return new PlayerDTO((IPlayer) clientSession.GetPlayer());
        }

        public IGameSession? GetPlayerCurrentGameSession(Guid playerId)
        {
            // Use a predicate to find the game session with the specified player ID
            return _gameSessionPool.Values.FirstOrDefault(
                g => g.GetPlayer1().GetPlayerGuid() == playerId || g.GetPlayer2().GetPlayerGuid() == playerId);
        }

        public IGameSession? GetGameSessionById(Guid gameId)
        {
            IGameSession? gameSession;
            _gameSessionPool.TryGetValue(gameId, out gameSession);
            return gameSession;
        }

        public int GetGameCount()
        {
            return this._gameSessionPool.Count;
        }

        public GameStateDTO? GetGameState(Guid gameId)
        {
            IGameSession? gameSession = this.GetGameSessionById(gameId);

            if (gameSession != null)
            {
                PlayerDTO player1DTO = new PlayerDTO((IPlayer) gameSession.GetPlayer1().GetPlayer());
                PlayerDTO player2DTO = new PlayerDTO((IPlayer) gameSession.GetPlayer2().GetPlayer());
                
                GameBoardDTO gameDTO = new GameBoardDTO(gameSession.GetBoard(), 
                    gameSession.GetLastMove()[0], 
                    gameSession.GetLastMove()[1], 
                    gameSession.IsLastMoveAPass(), 
                    gameSession.IsGameFinished());

                GameStateDTO gameSessionDTO = new GameStateDTO(gameSession.GetGuid(), player1DTO, player2DTO, gameDTO);

                return gameSessionDTO;
            }

            return null;
        }
    }
}