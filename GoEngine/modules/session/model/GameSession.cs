using System.Security.Cryptography;

using GoEngine.modules.session.@interface;
using GoEngine.modules.game.dto;
using GoEngine.modules.game;
using GoEngine.modules.board.@enum;
using GoEngine.modules.player;
using GoEngine.modules.player.dto;
using GoEngine.modules.player.@interface;
using GoEngine.modules.session.dto;
using GoEngine.modules.player.@enum;

namespace GoEngine.modules.session.model
{
    public class GameSession : IGameSession
    {
        //games have a hash id
        public readonly Guid Id;
        private readonly Game Game;

        private readonly IClientSession Player1;

        private readonly IClientSession Player2;

        public readonly NodeValuesEnum player1Piece = NodeValuesEnum.PLAYER_BLACK_PIECE;

        public readonly NodeValuesEnum player2Piece = NodeValuesEnum.PLAYER_WHITE_PIECE;

        // the one with vantage gets 1.5 extra score
        // the one without vantage plays first
        // player2 always plays second and always has advantage
        public readonly PlayerOptionsEnum playerWithAdvantage = PlayerOptionsEnum.PLAYER_2;

        public int player1Score { get; private set; } = 0;

        public int player2Score { get; private set; } = 0;

        //Id of the player that plays now
        public Guid whoPlaysNow { get; private set; }

        private readonly Object _playerMoveLock = new object();

        public GameSession(Guid id, IClientSession player1, IClientSession player2, GameOptions gameOptions)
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

        public IClientSession GetWhoPlaysNow() {
            if (this.whoPlaysNow == this.Player1.GetPlayerGuid())
            {
                return this.Player1;
            } else
            {
                return this.Player2;
            }
        }

        public IClientSession GetPlayer1()
        {
            return this.Player1;
        }

        public IClientSession GetPlayer2()
        {
            return this.Player2;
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
                IClientSession currentPlayer = this.whoPlaysNow == this.Player1.GetPlayerGuid() ? this.Player1 : this.Player2;

                if (isMoveSuccessful)
                {
                    IClientSession nextPlayer = this.whoPlaysNow == this.Player1.GetPlayerGuid() ? this.Player2 : this.Player1;
                    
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
                IClientSession currentPlayer = this.whoPlaysNow == this.Player1.GetPlayerGuid() ? this.Player1 : this.Player2;
                currentPlayer.NotifyOfGame();
            }
        }

        public char[][] GetBoard()
        {
            return this.Game.GetBoard();
        }

        public int[] GetLastMove()
        {
            return this.Game.LastMove;
        }

        public bool IsLastMoveAPass()
        {
            return this.Game.IsLastMoveAPass;
        }

        public bool IsGameFinished()
        {
            return this.Game.IsGameFinished;
        }
    }
}