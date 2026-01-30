namespace GoServer.modules.game
{
    //game options should not be changed after creation
    public record GameOptions
    {
        public readonly int BoardSize;
        
        // other possible options
        // timer for turns
        // degree of missing nodes on the board

        public GameOptions(int boardSize)
        {
            this.BoardSize = boardSize;
        }

    } 
}