using System.Collections.Concurrent;

using GoEngine.modules.session.@interface;

namespace GoEngine.modules.session
{
    /// <summary>
    /// A Client Session Service
    /// All running clients - external players or internal bots - are registered here
    /// </summary>
    public class ClientSessionService : IClientSessionService
    {
        private readonly ConcurrentDictionary<Guid, IClientSession> _playerSessionPool = new ConcurrentDictionary<Guid, IClientSession>();

        public Guid RegisterPlayerSession(IClientSession playerSession)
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

        public IClientSession? GetByGuid(Guid guid)
        {
            IClientSession? playerSession = this._playerSessionPool.GetValueOrDefault(guid);

            return playerSession;
        }

        public int GetSessionCount()
        {
            return this._playerSessionPool.Count;
        }
    }
}