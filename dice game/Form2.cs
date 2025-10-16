using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;//Allows code to be delayed by time

namespace dice_game
{
    public partial class Form2 : Form
    {
        int diceRoll1, diceRoll2, timer1Index, timer2Index, rounds, player1DiceRoll1, player1DiceRoll2, player1DiceRoll3, player2DiceRoll1, player2DiceRoll2, player2DiceRoll3, player1ScoreRound, player2ScoreRound, player1ScoreTotal, player2ScoreTotal;
        //declares variables
        private PictureBox[] dice1Animation, dice2Animation;////creates arrays for dices pictureboxes
        int dice1Index = -1;//index for dice1Animation manipulation
        int dice2Index = -1;//index for dice2Animation manipulation
        public Form2()
        {
            dice1Animation = new PictureBox[6];
            dice2Animation = new PictureBox[6];
            InitializeComponent();
            dice1Animation[0] = pictureBox1;//add picturebox1 to dice1Animation
            dice1Animation[1] = pictureBox2;//add picturebox2 to dice1Animation
            dice1Animation[2] = pictureBox3;//add picturebox3 to dice1Animation
            dice1Animation[3] = pictureBox4;//add picturebox4 to dice1Animation
            dice1Animation[4] = pictureBox5;//add picturebox5 to dice1Animation
            dice1Animation[5] = pictureBox6;//add picturebox6 to dice1Animation
            dice2Animation[0] = pictureBox7;//add picturebox7 to dice2Animation
            dice2Animation[1] = pictureBox8;//add picturebox8 to dice2Animation
            dice2Animation[2] = pictureBox9;//add picturebox9 to dice2Animation
            dice2Animation[3] = pictureBox10;//add picturebox10 to dice2Animation
            dice2Animation[4] = pictureBox11;//add picturebox11 to dice2Animation
            dice2Animation[5] = pictureBox12;//add picturebox12 to dice2Animation
        }

        private void buttonRollDice_Click(object sender, EventArgs e)
        {
            while (rounds != 5)//repeats the game for 5 rounds
            {
                if (buttonRollDice.Text == "Player 1 Roll Dice")//shows player 1's turn to roll the dice
                {
                    Random diceRoll = new Random();//creates dice roll function
                    int player1DiceRoll1 = diceRoll.Next(1, 6);//first dice roll
                    int player1DiceRoll2 = diceRoll.Next(1, 6);//second dice roll
                    diceRoll1 = player1DiceRoll1;//player1DiceRoll1 taken as a parameter for timer1_tick
                    diceRoll2 = player1DiceRoll2;//player1DiceRoll2 taken as a parameter for timer2_tick
                    timer1.Interval = 100;//sets timer1 interval to 100
                    timer1.Start();//starts timer1
                    timer2.Interval = 100;//sets timer2 interval to 100
                    timer2.Start();//starts timer2
                    player1ScoreRound = player1DiceRoll1 + player1DiceRoll2;//dice rolls added to player 1's round score
                    if (player1DiceRoll1 == player1DiceRoll2)//if dice rolls a double
                    {
                        int player1DiceRoll3 = diceRoll.Next(1, 6);//third dice roll
                        diceRoll1 = player1DiceRoll3;//player1DiceRoll3 taken as a parameter for timer1_tick
                        timer1.Interval = 100;//sets timer1 interval to 100
                        timer1.Start();//starts timer1
                        player1ScoreRound = player1ScoreRound + player1DiceRoll3;//adds third dice roll to player 1's round score
                    }
                    if (player1ScoreRound % 2 == 0)//if player 1's round score is even
                    {
                        player1ScoreTotal = player1ScoreTotal + 10;//+10 points to player 1's total score

                    }
                    if (player1ScoreRound % 2 == 1)//if player 1's round score is odd
                    {
                        player1ScoreTotal = player1ScoreTotal - 5;//-5 points to player 1's total score
                        if (player1ScoreTotal < 0)//if player 1's round  score < 0
                        {
                            player1ScoreTotal = 0;//player 1's round score = 0
                        }
                    }
                    buttonRollDice.Text = "Player 2 Roll Dice";//shows player 2's turn to roll the dice
                    break;//breaks out of loop
                }
                if (buttonRollDice.Text == "Player 2 Roll Dice")
                {
                    Random diceRoll = new Random();//creates dice roll function
                    int player2DiceRoll1 = diceRoll.Next(1, 6);//first dice roll
                    int player2DiceRoll2 = diceRoll.Next(1, 6);//second dice roll
                    diceRoll1 = player2DiceRoll1;//player2DiceRoll1 taken as a parameter for timer1_tick
                    timer1.Interval = 100;//sets timer1 interval to 100
                    timer1.Start();//starts timer1
                    timer2.Interval = 100;//sets timer2 interval to 100
                    timer2.Start();//starts timer2
                    player2ScoreRound = player2DiceRoll1 + player2DiceRoll2;//dice rolls added to player 2's round score
                    if (player2DiceRoll1 == player2DiceRoll2)//if dice rolls a double
                    {
                        int player2DiceRoll3 = diceRoll.Next(1, 6);//third dice roll
                        diceRoll1 = player2DiceRoll3;//player2DiceRoll3 taken as a parameter for timer1_tick
                        timer1.Interval = 100;//sets timer1 interval to 100
                        timer1.Start();//starts timer1
                        player2ScoreRound = player2ScoreRound + player2DiceRoll3;//adds third dice roll to player 2's round score
                    }
                    if (player2ScoreRound % 2 == 0)//if player 2's round score is even
                    {
                        player2ScoreTotal = player2ScoreTotal + 10;//+10 points to player 2's total score
                    }
                    if (player2ScoreRound % 2 == 1)//if player 2's round score is odd
                    {
                        player2ScoreTotal = player2ScoreTotal - 5;//-5 points to player 2's total score
                        if (player2ScoreTotal < 0)//if player 2's round  score < 0
                        {
                            player2ScoreTotal = 0;//player 2's round score = 0
                        }
                    }
                    rounds += 1;//a round has passed
                    label1.Visible = true;//makes label visible
                    label1.Text = "Round " + rounds + " Score" + Environment.NewLine + "Player 1   " + player1ScoreRound + Environment.NewLine + "Player 2    " + player2ScoreRound + Environment.NewLine + "Total Score" + Environment.NewLine + "Player 1    " + player1ScoreTotal + Environment.NewLine + "Player 2    " + player2ScoreTotal;//shows players round and total scores after each round
                    if (rounds == 5 && player1ScoreTotal == player2ScoreTotal)//if players have the same score after 5 rounds
                    {
                        player1ScoreTotal = 0;//resets player 1's total score
                        player2ScoreTotal = 0;//resets player 2's total score
                        buttonRollDice.Visible = false;//disables dice roll button
                        Thread.Sleep(500);//delays code by 1/2s
                        buttonBonusRollDice.Visible = true;//enables bonus round dice roll button 
                    }
                    else if (rounds == 5)//if players have played 5 rounds
                    {
                        if (player1ScoreTotal > player2ScoreTotal)//if player 1 won
                        {
                            buttonRollDice.Visible = false;//disables dice roll button
                            label1.Text = "Player 1 has won at " + player1ScoreTotal.ToString() + " points!";//displays winner
                            //Db.ADDdetails(, player1ScoreTotal.ToString);
                            playAgainButton.Visible = true;
                        }
                        if (player2ScoreTotal > player1ScoreTotal)//if player 1 won
                        {
                            buttonRollDice.Visible = false;//disables dice roll button
                            label1.Text = "Player 2 has won at " + player2ScoreTotal.ToString() + " points!";//displays winner
                            playAgainButton.Visible = true;
                        }
                    }
                    buttonRollDice.Text = "Player 1 Roll Dice";//shows player 1's turn to roll the dice
                    break;//breaks out of loop
                }
            }

        }

        private void buttonBonusRollDice_Click(object sender, EventArgs e)
        {
            while (player1ScoreTotal == 0 || player2ScoreTotal == 0)//repeats game until a player wins
            {
                if (buttonBonusRollDice.Text == "Player 1 Roll Dice")//if it is player 1's turn
                {
                    Random diceRoll = new Random();//creates dice roll function
                    int player1DiceRoll1 = diceRoll.Next(1, 6);//dice roll
                    diceRoll1 = player1DiceRoll1;//player1DiceRoll1 taken as a parameter for timer1_tick
                    timer1.Interval = 100;//sets timer1 interval to 100
                    timer1.Start();//starts timer1
                    player1ScoreRound = player1DiceRoll1;//dice roll added to player 1's total score
                    label1.Text = "Player 1 Dice Roll   " + player1ScoreRound + Environment.NewLine + "Player 2 Dice Roll   " + player2ScoreTotal;//shows players total scores
                    buttonBonusRollDice.Text = "Player 2 Roll Dice";//shows player 2's turn to roll the dice
                    break;//breaks out of loop
                }
                if (buttonBonusRollDice.Text == "Player 2 Roll Dice")//if it is player 2's turn
                {
                    Random diceRoll = new Random();//creates dice roll function
                    int player2DiceRoll1 = diceRoll.Next(1, 6);//dice roll
                    diceRoll1 = player2DiceRoll1;//player2DiceRoll1 taken as a parameter for timer1_tick
                    timer1.Interval = 100;//sets timer1 interval to 100
                    timer1.Start();//starts timer1
                    player2ScoreRound = player2DiceRoll1;//dice roll added to player 1's total score
                    label1.Text = "Player 1 Dice Roll   " + player1ScoreRound + Environment.NewLine + "Player 2 Dice Roll   " + player2ScoreTotal;//shows players total scores
                    buttonBonusRollDice.Text = "Player 1 Roll Dice";//shows player 1's turn to roll the dice
                    break;//breaks out of loop
                }
            }
            if (player1ScoreTotal != 0 && player2ScoreTotal != 0)//if players scores aren't equal
            {
                if (player1ScoreTotal > player2ScoreTotal)//if player 1 won
                {
                    label1.Text = "Player 1 has won at " + player1ScoreTotal.ToString() + " points!";//displays winner
                    playAgainButton.Visible = true;
                }
                if (player2ScoreTotal > player1ScoreTotal)//if player 2 won
                {
                    label1.Text = "Player 2 has won at " + player2ScoreTotal.ToString() + " points!";//displays winner
                    playAgainButton.Visible = true;
                    
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1Index++;//increments timer1Index
            if (timer1Index == 5)//if timer1Index points to last picturebox in array
            {
                timer1Index = -1;//points index to first picturebox in array
                dice1Animation[5].Visible = false;//hides last picturebox
                timer1.Interval = timer1.Interval + 50;//increases timer1 interval
            }
            if (timer1Index > -1)//if timer1Index < last picturebox in array
            {
                dice1Animation[timer1Index].Visible = false;//hides current picturbox
            }
            dice1Animation[timer1Index + 1].Visible = true;//makes next picturebox visible
            if (timer1.Interval == 400)//if timer1 interval reached 400 ticks
            {
                int counter = diceRoll1;//creates counter int from diceRoll1
                counter = counter - 1;//decrement counter
                if (dice1Animation[counter].Visible == true)//if diceRoll1 visible
                {
                    timer1Index = -1;//reset index
                    timer1.Stop();//stop timer1
                }
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2Index++;//increments timer2Index
            if (timer2Index == 5)//if timer2Index points to last picturebox in array
            {
                timer2Index = -1;//points index to first picturebox in array
                dice2Animation[5].Visible = false;//hides last picturebox
                timer2.Interval = timer2.Interval + 50;//increases timer2 interval
            }
            if (timer2Index > -1)//if timer2Index < last picturebox in array
            {
                dice2Animation[timer2Index].Visible = false;//hides current picturbox
            }
            dice2Animation[timer2Index + 1].Visible = true;//makes next picturebox visible
            if (timer2.Interval == 400)//if timer2 interval reached 400 ticks
            {
                int counter = diceRoll2;//creates counter int from diceRoll2
                counter = counter - 1;//decrement counter
                if (dice2Animation[counter].Visible == true)//if diceRoll2 visible
                {
                    timer2Index = -1;//reset index
                    timer2.Stop();//stop timer1
                }
            }
        }

        private void playAgainButton_Click(object sender, EventArgs e)
        {
            Form form2 = new Form2();
            form2.ShowDialog();//loads dice game (form2)
            this.Close();
        }


    }
}
