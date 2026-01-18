namespace GoEngine
{
    public record GameDTO
    {
        readonly int boardSize;

        readonly int lastMoveX;

        readonly int lastMoveY;

        readonly bool IsLastMoveAPass;

        readonly bool IsGameFinished;

        readonly char[][] board;

        public GameDTO(char[][] board, int lastMoveX, int lastMoveY, bool isLastMoveAPass, bool isGameFinished)
        {
            this.boardSize = board.Length;
            this.board = board;
            this.lastMoveX = lastMoveX;
            this.lastMoveY = lastMoveY;
            this.IsLastMoveAPass = isLastMoveAPass;
            this.IsGameFinished = isGameFinished;
        }
    }
}