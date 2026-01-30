using GoServer.modules.client.@interface;
using GoServer.modules.session.@interface;

namespace GoServer.modules.session.@interface
{
    public interface IClientSession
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