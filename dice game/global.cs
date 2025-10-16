using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dice_game
{
    class global
    {
        private static string player1Username = "player1";//player 1's username
        private static string player1Password = "123";//player 1's password
        private static string player2Username = "player2";//player 2's username
        private static string player2Password = "123";//player 2's password

        public static string globalPlayer1Username//makes a global variable for player 1's username 
        {
            get { return player1Username; }//gets string from local variable for player 1's username 
            set { player1Username = value; }//assigns string to global variable
        }

        public static string globalPlayer1Password//makes a global variable for player 2's password 
        {
            get { return player1Password; }//gets string from local variable for player 1's password
            set { player1Password = value; }//assigns string to global variable
        }

        public static string globalPlayer2Username//makes a global variable for player 1's username 
        {
            get { return player2Username; }//gets string from local variable for player 1's username
            set { player2Username = value; }//assigns string to global variable
        }

        public static string globalPlayer2Password//makes a global variable for player 2's password 
        {
            get { return player2Password; }//gets string from local variable for player 1's password
            set { player2Password = value; }//assigns string to global variable
        }
    }
}
