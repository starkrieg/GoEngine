using System.Collections.Concurrent;
using GoServer.modules.player.dto;
using GoServer.modules.session.dto;

namespace GoServer.modules.session.@interface
{
    public interface IGameSessionService
    {
        // return game Id
        Guid CreateNewGame(int boardSize, IClientSession client1, IClientSession client2);

        Dictionary<string, int> GetScoresInGame(IGameSession game);

        public PlayerDTO GetWhoPlaysNow(IGameSession game);

        public IGameSession? GetPlayerCurrentGameSession(Guid playerId);

        public IGameSession? GetGameSessionById(Guid gameId);

        public GameStateDTO? GetGameState(Guid gameId);

        public int GetGameCount();
    }
}