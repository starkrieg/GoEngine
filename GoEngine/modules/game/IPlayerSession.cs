using System.Net.WebSockets;
using GoEngine.modules;
using GoEngine.modules.game;

namespace GoEngine
{
    public interface IPlayerSession
    {
        public IClient GetPlayer();

        public Guid GetPlayerGuid();

        public string GetPlayerName();

        public void NotifyGameStart(IGameSession gameSession);

        public void NotifyGameEnd();

        public Task HandleSession();

        public Task NotifyOfGame();
    }
}