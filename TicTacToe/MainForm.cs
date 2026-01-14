using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TicTacToe.AI;
using TicTacToe.Game;

namespace TicTacToe
{
    public partial class MainForm : Form
    {
        private Board _board;

        public MainForm()
        {
            InitializeComponent();
            _board = new Board();
        }


        private void Button_Clicks(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (!btn.Name.StartsWith("btn"))
                return;

            int number;
            if (!int.TryParse(btn.Name.Replace("btn", ""), out number))
                return;

            int index = number - 1;

            if (!_board.MakeMove(index, Player.Human))
                return;

            btn.Text = "X";
            btn.Enabled = false;

            CheckGameEnd();
            ComputerMove();
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null)
            {
                MessageBox.Show("btn null");
                return;
            }

            //MessageBox.Show("Name: " + btn.Name);

            int number;
            if (!int.TryParse(btn.Name.Replace("btn", ""), out number))
            {
                MessageBox.Show("TryParse failed");
                return;
            }

            if (number < 1 || number > 9)
            {
                MessageBox.Show("Number out of range: " + number);
                return;
            }

            int index = number - 1;
            //MessageBox.Show("Index = " + index);

            if (!_board.MakeMove(index, Player.Human))
            {
                MessageBox.Show("MakeMove failed");
                return;
            }

            btn.Text = "X";
            btn.Enabled = false;

            if (CheckGameEnd())
                return;

            ComputerMove();
        }




        private void ComputerMove()
        {
            int depth = (int)numDepth.Value;

            int move = Minimax.FindBestMove(_board, depth);
            if (move == -1) return;

            _board.MakeMove(move, Player.Computer);

            Button btn = Controls.Find("btn" + (move + 1), true)[0] as Button;
            btn.Text = "O";
            btn.Enabled = false;

            CheckGameEnd();
        }

        private bool CheckGameEnd()
        {
            GameState state = _board.GetGameState();

            if (state == GameState.Ongoing)
                return false;

            string msg;

            switch (state)
            {
                case GameState.HumanWin:
                    msg = "Ai castigat!";
                    break;

                case GameState.ComputerWin:
                    msg = "Calculatorul a castigat!";
                    break;

                default:
                    msg = "Remiza!";
                    break;
            }

            MessageBox.Show(msg);
            DisableBoard();
            return true;
        }



        private void DisableBoard()
        {
            foreach (Control c in Controls)
            {
                if (c is Button btn && btn.Name.StartsWith("btn"))
                    btn.Enabled = false;
            }
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            _board.Reset();

            foreach (Control c in Controls)
            {
                if (c is Button btn && btn.Name.StartsWith("btn"))
                {
                    btn.Text = "";
                    btn.Enabled = true;
                }
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
