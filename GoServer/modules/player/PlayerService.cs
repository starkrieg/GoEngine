using System.Collections.Concurrent;
using GoServer.modules.player.@interface;
using GoServer.modules.player.dto;
using GoServer.modules.player.model;
using Microsoft.VisualBasic;

namespace GoServer.modules.player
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
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Player name cannot be empty!");
            }
            
            // TODO - limit name length

            Player playerClient;

            // name check and addition to pool must be atomic
            // this is to prevent double entry of the same name due to concurrency
            lock (_lock_player_Id) {
                // check for player name uniqueness
                bool isExistName = _playerPool.Values.Any( player => player.GetName() == name);
                if (isExistName)
                {
                    throw new Exception("Player name already exists!");
                }

                playerClient = new Player(GetNextPlayerId(), name);

                _playerPool.TryAdd(playerClient.GetGuid(), playerClient);
            }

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