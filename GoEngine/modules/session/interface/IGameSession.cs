using System.Security.Cryptography;

using GoEngine.modules.player.dto;
using GoEngine.modules.session.dto;

namespace GoEngine.modules.session.@interface
{
    public interface IGameSession
    {
        public Guid GetGuid();
        
        public IClientSession GetWhoPlaysNow();

        public IClientSession GetPlayer1();

        public IClientSession GetPlayer2();

        public char[][] GetBoard();

        public int[] GetLastMove();

        public bool IsLastMoveAPass();

        public bool IsGameFinished();

        public void PlayMove(Guid playerId, int x, int y);

    }
}