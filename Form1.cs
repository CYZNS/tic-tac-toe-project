using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tic_tac_toe_project.Properties;

namespace tic_tac_toe_project
{
    public partial class Form1 : Form
    {
        stGameStatus gameStatus;
        enplayer playerTurn = enplayer.player1;
        
        public Form1()
        {
            InitializeComponent();
        }
        enum enplayer { player1 =1 , player2 = 2};

        enum enWinner { player1 , player2 , draw,GameInProgress};

        struct stGameStatus
        {
            public enWinner winner;
            public bool GameOver;
            public short playCount;
        }

        //string performMove(PictureBox pb)
        //{
        //    string prev = "";
        //    if (lbPlayer.Text.Equals("Player 1"))
        //    {
        //        pb.Image = Resources.letter_x_4553028;
        //        pb.Tag = "Player 1";
        //        prev = "Player 1";
        //        lbPlayer.Text = "Player 2";
        //    }

        //    else if (lbPlayer.Text.Equals("Player 2"))
        //    {
        //        pb.Image = Resources.letter_y_8030163;
        //        pb.Tag = "Player 2";
        //        prev = "Player 2";
        //        lbPlayer.Text = "Player 1";
        //    }
        //    return prev;
        //}

        public void restartGame()
        {
            resetButton(pb1);
            resetButton(pb2);
            resetButton(pb3);
            resetButton(pb4);
            resetButton(pb5);
            resetButton(pb6);
            resetButton(pb7);
            resetButton(pb8);
            resetButton(pb9);
            playerTurn = enplayer.player1;
            lbPlayer.Text = "player1";
            gameStatus.playCount = 0;
            gameStatus.GameOver = false;
            gameStatus.winner = enWinner.GameInProgress;
            lbWinner.Text = "IN progress";

        }
        public void resetButton(PictureBox pb)
        {
            pb.Image = Resources.question_mark_5726716;
            pb.Tag = "?";
            pb.BackColor = Color.Transparent;
        }

        public void endGame()
        {
            lbPlayer.Text = "GameOver";
            lbWinner.Text = gameStatus.winner.ToString();

        }
        bool checkValues(PictureBox picture1, PictureBox picture2, PictureBox picture3)
        {
            if (Convert.ToString(picture1.Tag) !="?" && Convert.ToString(picture1.Tag) == Convert.ToString(picture2.Tag) && Convert.ToString(picture2.Tag) == picture3.Tag.ToString())
            {
                picture1.BackColor = Color.GreenYellow;
                picture2.BackColor = Color.GreenYellow;
                picture3.BackColor = Color.GreenYellow;

                if(picture1.Tag.ToString()=="X")
                {
                    gameStatus.winner = enWinner.player1;
                    gameStatus.GameOver = true;
                    endGame();
                    return true;
                }
                else
                {
                    gameStatus.winner = enWinner.player2;
                    gameStatus.GameOver = true;
                    endGame(); 
                    return true;
                }
            }  
           
           gameStatus.GameOver = false;
            return false;
        }
        public void checkWinner()
        {
            if (checkValues(pb1, pb2, pb3))
                return;
            else if(checkValues(pb4, pb5, pb6))
                    return;
            else if (checkValues(pb7, pb8, pb9))
                return;
            else if (checkValues(pb1, pb4, pb7))
                return;
            else if (checkValues(pb2, pb5, pb8))
                return;
            else if (checkValues(pb3, pb6, pb9))
                return;
            else if (checkValues(pb1, pb5, pb9))
                return;
            else if (checkValues(pb3, pb5, pb7))
                return;
        }
        // bool determineWinner(string winnerName)
        // {
           
        //    if (checkValues(pb1,pb5,pb9))
        //    {
        //        pb1.BackColor = Color.Green;
        //        pb5.BackColor = Color.Green;
        //        pb9.BackColor = Color.Green;
        //        lbWinner.Text = winnerName;
        //        return true;
        //    }
        //    else if (Convert.ToString(pb3.Tag).Equals(Convert.ToString(pb5.Tag)) && Convert.ToString(pb5.Tag).Equals(Convert.ToString(pb7.Tag)))
        //    {
        //        pb3.BackColor = Color.Green;
        //        pb5.BackColor = Color.Green;
        //        pb7.BackColor = Color.Green;
        //        lbWinner.Text = winnerName;
        //        return true;
        //    }
        //    else if (Convert.ToString(pb1.Tag).Equals(Convert.ToString(pb2.Tag)) && Convert.ToString(pb2.Tag).Equals(Convert.ToString(pb3.Tag)))
        //    {
        //        pb1.BackColor = Color.Green;
        //        pb2.BackColor = Color.Green;
        //        pb3.BackColor = Color.Green;
        //        lbWinner.Text = winnerName;
        //        return true;
        //    }
        //    else if (Convert.ToString(pb4.Tag).Equals(Convert.ToString(pb5.Tag)) && Convert.ToString(pb5.Tag).Equals(Convert.ToString(pb6.Tag)))
        //    {
        //        pb4.BackColor = Color.Green;
        //        pb5.BackColor = Color.Green;
        //        pb6.BackColor = Color.Green;
        //        lbWinner.Text = winnerName;
        //        return true;
        //    }
        //    else if (Convert.ToString(pb7.Tag).Equals(Convert.ToString(pb8.Tag)) && Convert.ToString(pb8.Tag).Equals(Convert.ToString(pb9.Tag)))
        //    {
        //        pb7.BackColor = Color.Green;
        //        pb8.BackColor = Color.Green;
        //        pb9.BackColor = Color.Green;
        //        lbWinner.Text = winnerName;
        //        return true;
        //    }
        //    else if (Convert.ToString(pb1.Tag).Equals(Convert.ToString(pb4.Tag)) && Convert.ToString(pb4.Tag).Equals(Convert.ToString(pb7.Tag)))
        //    {
        //        pb1.BackColor = Color.Green;
        //        pb4.BackColor = Color.Green;
        //        pb7.BackColor = Color.Green;
        //        lbWinner.Text = winnerName;
        //        return true;
        //    }
        //    else if (Convert.ToString(pb2.Tag).Equals(Convert.ToString(pb5.Tag)) && Convert.ToString(pb5.Tag).Equals(Convert.ToString(pb8.Tag)))
        //    {
        //        pb2.BackColor = Color.Green;
        //        pb5.BackColor = Color.Green;
        //        pb8.BackColor = Color.Green;
        //        lbWinner.Text = winnerName;
        //        return true;
        //    }
        //    else if (Convert.ToString(pb3.Tag).Equals(Convert.ToString(pb6.Tag)) && Convert.ToString(pb6.Tag).Equals(Convert.ToString(pb9.Tag)))
        //    {
        //        pb3.BackColor = Color.Green;
        //        pb6.BackColor = Color.Green;
        //        pb9.BackColor = Color.Green;
        //        lbWinner.Text = winnerName;
        //        return true;
        //    }
        //    else
        //        return false;
        //}
        public void changeImage(PictureBox pb)
        {
            if(pb.Tag.ToString()=="?")
            {
                switch(playerTurn)
                {
                    case enplayer.player1:
                        pb.Image= Resources.Red_X_Letter_PNG;
                        playerTurn = enplayer.player2;
                        lbPlayer.Text = "Player2";
                        gameStatus.playCount++;
                        pb.Tag = "X";
                        checkWinner();
                        break;

                    case enplayer.player2:
                        pb.Image = Resources.red_O_letter;
                        playerTurn = enplayer.player1;
                        lbPlayer.Text = "player1";
                        gameStatus.playCount++;
                        pb.Tag = "Y";
                        checkWinner();
                        break;

                }
            }
            else
            {
                MessageBox.Show("Wrong Choice","Wrong",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if(gameStatus.playCount==9)
            {
                gameStatus.GameOver = true;
                gameStatus.winner =  enWinner.draw;
                endGame();
            }
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color white = Color.White;
            Pen pen = new Pen(white);

            pen.Width = 10;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            
            e.Graphics.DrawLine(pen, 260, 110, 260, 450);
            e.Graphics.DrawLine(pen, 450, 110, 450, 450);
            e.Graphics.DrawLine(pen, 100, 210, 610, 210);
            e.Graphics.DrawLine(pen, 100, 335, 610, 335);
        }

        private void pb_Click(object sender, EventArgs e)
        {
            changeImage((PictureBox)sender);

            //determineWinner(performMove((PictureBox)sender));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            restartGame();
        }
    }
}
