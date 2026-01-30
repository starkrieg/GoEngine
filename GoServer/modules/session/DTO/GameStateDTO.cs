using GoServer.modules.player.dto;
using GoServer.modules.game.dto;

namespace GoServer.modules.session.dto
{
    public record GameStateDTO
    {
        readonly Guid Id;
        
        readonly PlayerDTO player1;

        readonly PlayerDTO player2;

        readonly GameBoardDTO gameDTO;

        public GameStateDTO(Guid id, PlayerDTO player1, PlayerDTO player2, GameBoardDTO gameDTO)
        {
            this.Id = id;
            this.player1 = player1;
            this.player2 = player2;
            this.gameDTO = gameDTO;
        }
    }
}