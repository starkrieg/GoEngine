using System.Collections.Concurrent;
using GoEngine.modules;
using GoEngine.modules.game;

namespace GoEngine;

public class PlayerService : IPlayerService
{
    private readonly object _lock_player_Id = new object();

    private ConcurrentDictionary<Guid, IClient> _playerPool = new ConcurrentDictionary<Guid, IClient>();

    private Guid GetNextPlayerId()
    {
        lock (_lock_player_Id) {
            return Guid.CreateVersion7();
        }
    }

    public NewPlayerDTO RegisterPlayer(string name)
    {
        if (name == null || name.Length == 0)
        {
            throw new Exception("Player name cannot be empty!");
        }

        //TODO - check for player name uniqueness

        PlayerClient playerClient = new PlayerClient(GetNextPlayerId(), name);

        _playerPool.TryAdd(playerClient.GetGuid(), playerClient);

        return new NewPlayerDTO(playerClient.GetGuid(), playerClient.GetName()) ;
    }

    public IClient? GetByGuid(Guid guid)
    {
        IClient? client = this._playerPool.GetValueOrDefault(guid);

        return client;
    }

    public int GetPlayerCount()
    {
        return this._playerPool.Count;
    }
}