using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using TicTacToe.Game;
using System.Collections.Generic;

namespace TicTacToe.AI
{
    public static class Minimax
    {
        public static int FindBestMove(Board board, int maxDepth)
        {
            int bestScore = int.MinValue;
            int bestMove = -1;

            foreach (int move in board.GetAvailableMoves())
            {
                Board copy = new Board(board);
                copy.MakeMove(move, Player.Computer);

                int score = MinimaxRec(copy, maxDepth - 1, false);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }

            return bestMove;
        }

        private static int MinimaxRec(Board board, int depth, bool isMax)
        {
            GameState state = board.GetGameState();

            if (state == GameState.ComputerWin)
                return 10 + depth;

            if (state == GameState.HumanWin)
                return -10 - depth;

            if (state == GameState.Draw || depth == 0)
                return 0;

            if (isMax)
            {
                int best = int.MinValue;
                foreach (int move in board.GetAvailableMoves())
                {
                    Board copy = new Board(board);
                    copy.MakeMove(move, Player.Computer);
                    best = Math.Max(best, MinimaxRec(copy, depth - 1, false));
                }
                return best;
            }
            else
            {
                int best = int.MaxValue;
                foreach (int move in board.GetAvailableMoves())
                {
                    Board copy = new Board(board);
                    copy.MakeMove(move, Player.Human);
                    best = Math.Min(best, MinimaxRec(copy, depth - 1, true));
                }
                return best;
            }
        }
    }
}
