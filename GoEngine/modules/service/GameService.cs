using System.Collections.Concurrent;
using GoEngine.modules;
using GoEngine.modules.game;

namespace GoEngine;

public class GameService : IGameService
{
    private readonly object _lock_gameId = new object();

    private ConcurrentDictionary<Guid, IGameSession> _gameSessionPool = new ConcurrentDictionary<Guid, IGameSession>();

    private Guid GetNextGameId()
    {
        lock (_lock_gameId) {
            return Guid.CreateVersion7();
        }
    }

    public Guid CreateNewGame(int boardSize, IPlayerSession player1, IPlayerSession player2)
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
        return game.GetWhoPlaysNow();
    }

    public IGameSession? GetPlayerCurrentGameSession(Guid playerId)
    {
        // Use a predicate to find the game session with the specified player ID
        return _gameSessionPool.Values.FirstOrDefault(g => g.GetIdPlayer1() == playerId || g.GetIdPlayer2() == playerId);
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

}