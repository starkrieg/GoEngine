using System.Collections.Concurrent;
using GoEngine.modules.player.@interface;
using GoEngine.modules.player.dto;
using GoEngine.modules.player.model;

namespace GoEngine.modules.player
{
    public class PlayerService : IPlayerService
    {
        private readonly object _lock_player_Id = new object();

        private ConcurrentDictionary<Guid, IPlayer> _playerPool = new ConcurrentDictionary<Guid, IPlayer>();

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

            Player playerClient = new Player(GetNextPlayerId(), name);

            _playerPool.TryAdd(playerClient.GetGuid(), playerClient);

            return new NewPlayerDTO(playerClient.GetGuid(), playerClient.GetName()) ;
        }

        public IPlayer? GetByGuid(Guid guid)
        {
            IPlayer? client = this._playerPool.GetValueOrDefault(guid);

            return client;
        }

        public int GetPlayerCount()
        {
            return this._playerPool.Count;
        }
    }
}