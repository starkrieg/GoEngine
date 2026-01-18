using System.Security.Cryptography;
using GoEngine.modules.game.model;

namespace GoEngine.modules.game
{
    public class GameSession : IGameSession
    {
        //games have a hash id
        private readonly Guid Id;
        private readonly Game Game;

        private readonly IPlayerSession Player1;

        private readonly IPlayerSession Player2;

        private readonly NodeValuesEnum player1Piece = NodeValuesEnum.PLAYER_BLACK_PIECE;

        private readonly NodeValuesEnum player2Piece = NodeValuesEnum.PLAYER_WHITE_PIECE;

        // the one with vantage gets 1.5 extra score
        // the one without vantage plays first
        // player2 always plays second and always has advantage
        private readonly PlayerOptionsEnum playerWithAdvantage = PlayerOptionsEnum.PLAYER_2;

        private readonly int player1Score = 0;

        private readonly int player2Score = 0;

        //Id of the player that plays now
        private Guid whoPlaysNow;

        private readonly Object _playerMoveLock = new object();

        public GameSession(Guid id, IPlayerSession player1, IPlayerSession player2, GameOptions gameOptions)
        {
            if (gameOptions.BoardSize < 5 || gameOptions.BoardSize > 21) {
                // invalid board size
                throw new Exception("Invalid board size! Must be a number between 5 and 21!");
            }
            if (player1 == null || player2 == null) {
                // a game requires two players
                throw new Exception("A game requires two (2) players!");
            }
            //
            this.Id = id;
            this.Game = new Game(gameOptions.BoardSize);
            
            // use a random number as luck throw to decide who gets vantage
            // the one with vantage gets 1.5 extra score
            // the one without vantage plays first
            bool isVantagePlayer1 = RandomNumberGenerator.GetInt32(1, 2) % 2 == 0;

            // decide who are player 1 and 2 based on who got the advantage
            
            // the one who gets advantage must be the player2
            // the one without advantage plays first
            if (isVantagePlayer1)
            {
                this.Player2 = player1;
                this.Player1 = player2;
            } else
            {
                this.Player2 = player2;
                this.Player1 = player1;
            }

            // Player1 always plays first
            this.whoPlaysNow = player1.GetPlayerGuid();
        }

        public Guid GetGuid()
        {
            return this.Id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(this.Id);
        }

        // Don't give direct access to the object data
        // Return a DTO
        public PlayerDTO GetWhoPlaysNow() {
            if (this.whoPlaysNow == this.Player1.GetPlayerGuid())
            {
                return new PlayerDTO(this.Player1);
            } else
            {
                return new PlayerDTO(this.Player2);
            }
        }

        public Guid GetIdPlayer1()
        {
            return this.Player1.GetPlayerGuid();
        }

        public Guid GetIdPlayer2()
        {
            return this.Player2.GetPlayerGuid();
        }

        public GameSessionDTO GetGameState()
        {
            PlayerDTO player1DTO = new PlayerDTO(this.Player1);
            PlayerDTO player2DTO = new PlayerDTO(this.Player2);
            
            GameDTO gameDTO = new GameDTO(this.Game.GetBoard(), 
                this.Game.GetLastMove()[0], 
                this.Game.GetLastMove()[1], 
                this.Game.IsLastMoveAPass, 
                this.Game.IsGameFinished);

            GameSessionDTO gameSessionDTO = new GameSessionDTO(this.GetGuid(), player1DTO, player2DTO, gameDTO);

            return gameSessionDTO;
        }

        public void PlayMove(Guid playerId, int x, int y)
        {
            try
            {
                lock (this._playerMoveLock) {
                    if (playerId != this.whoPlaysNow) {
                        // not your turn to play, block
                        throw new Exception("It is NOT your turn to play!");
                    }
                }

                NodeValuesEnum pieceToPlay = this.whoPlaysNow == this.Player1.GetPlayerGuid() 
                    ? player1Piece : player2Piece;

                bool isMoveSuccessful = this.Game.PlayMove(pieceToPlay, x, y);

                //setup players to notify
                IPlayerSession currentPlayer = this.whoPlaysNow == this.Player1.GetPlayerGuid() ? this.Player1 : this.Player2;

                if (isMoveSuccessful)
                {
                    IPlayerSession nextPlayer = this.whoPlaysNow == this.Player1.GetPlayerGuid() ? this.Player2 : this.Player1;
                    
                    // setup next turn
                    this.whoPlaysNow = this.whoPlaysNow == this.Player1.GetPlayerGuid() ? this.Player2.GetPlayerGuid() : this.Player1.GetPlayerGuid();

                    // notify current player of successful move, current board, and who plays next
                    currentPlayer.NotifyOfGame();
                    // notify next player that "a move was made" on a position, current board, and who plays next (them)
                    nextPlayer.NotifyOfGame();
                } else
                {
                    // notify current player of bad move for any reason
                    currentPlayer.NotifyOfGame();
                }
                

            } catch (Exception e)
            {
                //something went wrong
                //try to notify current player that something went wrong
                IPlayerSession currentPlayer = this.whoPlaysNow == this.Player1.GetPlayerGuid() ? this.Player1 : this.Player2;
                currentPlayer.NotifyOfGame();
            }
        }
    }
}