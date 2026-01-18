using System.Security.Cryptography;
using GoEngine.modules.game.model;

namespace GoEngine.modules.game
{
    public interface IGameSession
    {
        public Guid GetGuid();
        
        public PlayerDTO GetWhoPlaysNow();

        public Guid GetIdPlayer1();

        public Guid GetIdPlayer2();

        public GameSessionDTO GetGameState();

        public void PlayMove(Guid playerId, int x, int y);

    }
}