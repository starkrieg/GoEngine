namespace GoEngine
{
    public record GameSessionDTO
    {
        readonly Guid Id;
        
        readonly PlayerDTO player1;

        readonly PlayerDTO player2;

        readonly GameDTO gameDTO;

        public GameSessionDTO(Guid id, PlayerDTO player1, PlayerDTO player2, GameDTO gameDTO)
        {
            this.Id = id;
            this.player1 = player1;
            this.player2 = player2;
            this.gameDTO = gameDTO;
        }
    }
}