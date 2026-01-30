using System.Security.Cryptography;
using GoServer.modules.board.@enum;
using GoServer.modules.board;

namespace GoServer.modules.game
{
    public class Game
    {
    	public readonly int boardSize;
        public NodeBoard currentBoardState { get; private set; }

        //history of board states - TODO make these immutable
        public List<NodeBoard> boardHistory { get; private set; } = [];

        //last move in [X,Y]
        public int[] LastMove { get; private set; } = new int[]{ -1 , -1 };
        
        public bool IsLastMoveAPass { get; private set; } = false;

        public bool IsGameFinished { get; private set; } = false;

        public Game(int boardSize) {
            if (boardSize < 5 || boardSize > 21) {
                // invalid board size
                throw new Exception("Invalid board size! Must be a number between 5 and 21!");
            }           
            this.boardSize = boardSize;
            this.currentBoardState = new NodeBoard(new int[this.boardSize, this.boardSize]);
        }
    
        public int[] GetLastMove()
        {
            return (int[]) this.LastMove.Clone();
        }

        public bool PlayMove(NodeValuesEnum piece, int x, int y) {
            if (this.IsGameFinished)
            {
                throw new Exception("The game is already finished!");
            }
            // check if move is valid
            // walk over current NodeBoard and check the validity of the move and its impact
            bool isMoveValid = CheckIfMoveIsValid(piece, x, y);

            if (!isMoveValid) {
                // not valid move, throw exception with details
                throw new Exception("Not a valid move.....");
            }

            if (x == -1 && y == 1)
            {
                //if last player did a pass, then a pass now means game over
                if (this.IsLastMoveAPass)
                {
                    this.IsGameFinished = true;
                    return true;
                }
                this.IsLastMoveAPass = true;
                this.LastMove = [x, y];
                return true;
            }
        
            // instructions
            //do not modify current NodeBoard inplace!
            //this object remains unchanged, and allowing review of previous game states later
            //perform modification over the currentBoard object

            //GetSimpleBoard returns a copy
            int[,] currentBoard = this.currentBoardState.GetSimpleBoard();

            // TODO - process the impact of the play on the currentBoard
            // the change will modify the original in[][] board, which will generate a new NodeBoard

            // make current move
            currentBoard[x,y] = (int) piece;
        
            // TODO - analyze the neighbor nodes and chains for the impact of the move
            // check if the nodes have pieces. 
            // If piece is from other player, check its chain. 
            // if chain 0 liberties, then replace all nodes from chain with empty piece

            NodeBoard newBoardState = new NodeBoard(currentBoard);
            this.boardHistory.Add(this.currentBoardState);
            this.currentBoardState = newBoardState;
            //use new node board state to update scoring
            // update game board and score

            this.IsLastMoveAPass = false;
            this.LastMove = [x, y];

            // true means successful play
            return true;
        }

        private bool CheckIfMoveIsValid(NodeValuesEnum playedPiece, int x, int y) {
            NodeBoard nodeBoard = this.currentBoardState;
            // TODO - CheckIfMoveIsValid
            return true;
        }

        public char[][] GetBoard()
        {
            return BuildPrintableBoard();
        }

        private char[][] BuildPrintableBoard()
        {
            char[][] printableBoard = new char[boardSize][];
            for (int row = 0; row < boardSize; row++) {
                char[] rowOfChars = new char[boardSize];
              for (int idx = 0; idx < boardSize; idx++)
                {
                    NodeValuesEnum value = this.currentBoardState.GetValueAt(row, idx);
                    char printValue = '#';
                    switch(value)
                    {
                        case NodeValuesEnum.OPEN_PIECE:
                            printValue = '.';
                            break;
                        case NodeValuesEnum.PLAYER_BLACK_PIECE:
                            printValue = 'X';
                            break;
                        case NodeValuesEnum.PLAYER_WHITE_PIECE:
                            printValue = 'O';
                            break;
                        case NodeValuesEnum.BLOCKED_PIECE:
                            printValue = '#';
                            break;
                    }
                    rowOfChars[idx] = printValue;
                }
                printableBoard[row] = rowOfChars;
            }
            return printableBoard;
        }

        public int GetBoardSize() {
            return this.boardSize;
        }

    }
}
