using System.Collections.Concurrent;
using GoEngine.modules;
using GoEngine.modules.game;

namespace GoEngine;

public class PlayerSessionService : IPlayerSessionService
{
    private ConcurrentDictionary<Guid, IPlayerSession> _playerSessionPool = new ConcurrentDictionary<Guid, IPlayerSession>();

    public Guid RegisterPlayerSession(IPlayerSession playerSession)
    {
        if (playerSession == null)
        {
            throw new Exception("Cannot register empty player session!");
        }

        Guid playerId = playerSession.GetPlayerGuid();
        bool isAdded = _playerSessionPool.TryAdd(playerId, playerSession);

        if (!isAdded)
        {
            //not added mean a session alredy exists for this guid
            //someone could be trying to open multiple connections for the same player
            throw new Exception("Player session already registered!");
        }

        return playerId;
    }

    public IPlayerSession? GetByGuid(Guid guid)
    {
        IPlayerSession? playerSession = this._playerSessionPool.GetValueOrDefault(guid);

        return playerSession;
    }

    public int GetSessionCount()
    {
        return this._playerSessionPool.Count;
    }
}