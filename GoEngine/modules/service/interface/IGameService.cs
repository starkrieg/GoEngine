using System.Collections.Concurrent;
using GoEngine.modules;
using GoEngine.modules.game;

namespace GoEngine;

public interface IGameService
{
    // return game Id
    Guid CreateNewGame(int boardSize, IPlayerSession player1, IPlayerSession player2);

    Dictionary<string, int> GetScoresInGame(IGameSession game);

    public PlayerDTO GetWhoPlaysNow(IGameSession game);

    public IGameSession? GetPlayerCurrentGameSession(Guid playerId);

    public IGameSession? GetGameSessionById(Guid gameId);

    public int GetGameCount();
}