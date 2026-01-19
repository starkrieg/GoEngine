using GoEngine.modules.client.@interface;
using GoEngine.modules.session.@interface;

namespace GoEngine.modules.session.@interface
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