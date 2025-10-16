using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace dice_game
{
    public partial class Form1 : Form
    {
        Boolean player1LoggedIn, player2LoggedIn;//checks if players are logged in
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            if (player1LoggedIn == true && player2LoggedIn == true)//if both players are logged in
            {
                Form form2 = new Form2();
                form2.ShowDialog();//loads dice game (form2)
            }
            else if (player1LoggedIn != true || player2LoggedIn != true)//if either players aren't logged in
            {
                MessageBox.Show("Not all players are logged in");//shows players can't play without logging in
            }
        }

        private void buttonPlayer1Login_Click(object sender, EventArgs e)//if player 1 login button is clicked
        {
            string player1UsernameAttempt = textBoxPlayer1Username.Text;
            string player1PasswordAttempt = textBoxPlayer1Password.Text;
            string Pword2 = Db.Getdetails(player1UsernameAttempt);
            MessageBox.Show(Pword2);
            if (player1PasswordAttempt == Pword2)
            {
                MessageBox.Show("login ok");
                player1LoggedIn = true;//player is logged in
            }
            else if (player1PasswordAttempt == Pword2)
            {
                MessageBox.Show("login NOT OK");
            }

//            string textBoxPlayer1UsernameAttempt = textBoxPlayer1Username.Text;//assigns username attempt to string
//            string textBoxPlayer1PasswordAttempt = textBoxPlayer1Password.Text;//assigns password attempt to string
//            if (textBoxPlayer1UsernameAttempt == global.globalPlayer1Username.ToString())//checks if username attempt = username 
//            {
//                if (textBoxPlayer1PasswordAttempt == global.globalPlayer1Password.ToString())//checks if password attempt = password
//                {
//                    MessageBox.Show("Player 1 successfully logged in");//shows player is logged in
//                    player1LoggedIn = true;//player is logged in
//                }
//                else
//                {
//                    MessageBox.Show("Login failed");//shows login failed 
//                }
//            }
//            else
//            {
//                MessageBox.Show("Login failed");//shows login failed
//            }
          }

        private void buttonPlayer2Login_Click(object sender, EventArgs e)//if player 1 login button is clicked
        {
            string player2UsernameAttempt = textBoxPlayer2Username.Text;
            string player2PasswordAttempt = textBoxPlayer2Password.Text;
            string Pword2 = Db.Getdetails(player2UsernameAttempt);
            MessageBox.Show(Pword2);
            if (player2PasswordAttempt == Pword2)
            {
                MessageBox.Show("login ok");
                player2LoggedIn = true;//player is logged in
            }
            else if (player2PasswordAttempt == Pword2)
            {
                MessageBox.Show("login NOT OK");
            }

//            string textBoxPlayer2UsernameAttempt = textBoxPlayer2Username.Text;//assigns username attempt to string
//            string textBoxPlayer2PasswordAttempt = textBoxPlayer2Password.Text;//assigns password attempt to string
//            if (textBoxPlayer2UsernameAttempt == global.globalPlayer2Username.ToString())//checks if username attempt = username 
//            {
//                if (textBoxPlayer2PasswordAttempt == global.globalPlayer2Password.ToString())//checks if password attempt = password
//                {
//                    MessageBox.Show("Player 2 successfully logged in");//shows player is logged in
//                    player2LoggedIn = true;//player is logged in
//                }
//                else
//                {
//                    MessageBox.Show("Login failed");//shows login failed
//                }
//            }
//            else
//            {
//                MessageBox.Show("Login failed");//shows login failed
//            }
        }

        private void buttonCreateAccount_Click(object sender, EventArgs e)
        {
            string username = textBoxCreateAccountUsername.Text;
            string pword = textBoxCreateAccountPassword.Text;
            Db.ADDdetails(username, pword);
        }
    }
}
