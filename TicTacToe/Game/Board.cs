using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace TicTacToe.Game
{
    public class Board
    {
        public Player[,] Cells { get; private set; }

        public Board()
        {
            Cells = new Player[3, 3];
            Reset();
        }

        public Board(Board other)
        {
            Cells = new Player[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    Cells[i, j] = other.Cells[i, j];
        }

        public void Reset()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    Cells[i, j] = Player.None;
        }

        public bool MakeMove(int index, Player player)
        {
            int row = index / 3;
            int col = index % 3;

            if (Cells[row, col] != Player.None)
                return false;

            Cells[row, col] = player;
            return true;
        }

        public List<int> GetAvailableMoves()
        {
            List<int> moves = new List<int>();

            for (int i = 0; i < 9; i++)
            {
                int r = i / 3;
                int c = i % 3;
                if (Cells[r, c] == Player.None)
                    moves.Add(i);
            }

            return moves;
        }

        public GameState GetGameState()
        {
            int[,] lines =
            {
                {0,1,2}, {3,4,5}, {6,7,8},
                {0,3,6}, {1,4,7}, {2,5,8},
                {0,4,8}, {2,4,6}
            };

            for (int i = 0; i < lines.GetLength(0); i++)
            {
                Player a = Cells[lines[i, 0] / 3, lines[i, 0] % 3];
                Player b = Cells[lines[i, 1] / 3, lines[i, 1] % 3];
                Player c = Cells[lines[i, 2] / 3, lines[i, 2] % 3];

                if (a != Player.None && a == b && b == c)
                {
                    return a == Player.Human
                        ? GameState.HumanWin
                        : GameState.ComputerWin;
                }
            }


            return GetAvailableMoves().Count == 0 ? GameState.Draw : GameState.Ongoing;
        }
    }
}
