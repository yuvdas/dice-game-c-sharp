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
    class Db
    {
        public static OleDbConnection GetConnection()
        {
            string connString = @" Provider=Microsoft.ACE.OLEDB.12.0;Data Source='U:\Visual Studio 2013\Projects\dice game\dice game\Database.accdb'";
            return new OleDbConnection(connString);
        }

        public static string Getdetails(string Uname)
        {

            string LBname = "";

            OleDbConnection myConnection = Db.GetConnection();
            string myQuery = "select * from Table1 where Username = '" + Uname + "'";
            OleDbCommand myCommand = new OleDbCommand(myQuery, myConnection);

            try
            {
                myConnection.Open();
                OleDbDataReader reader = myCommand.ExecuteReader();
                while (reader.Read())
                {
                    string Dataneeded = "UserPassword";
                    LBname = reader[Dataneeded].ToString();
                    return LBname;
                }
            }
            catch (Exception ex)
            {
                LBname = "Exception in DBHandler" + ex;
                return LBname;
            }
            finally
            {
                myConnection.Close();

            }

            return LBname;//
        }

        public static string ADDdetails(string Uname, string Upword)//
        {
            string connString = @" Provider=Microsoft.ACE.OLEDB.12.0;Data Source='U:\Visual Studio 2013\Projects\dice game\dice game\Database.accdb'";
            OleDbConnection myConnection = new OleDbConnection(connString);
            string myQuery = "INSERT INTO Table1( Username, UserPassword)  VALUES ( '" + Uname + "' , '" + Upword + "')";
            OleDbCommand myCommand = new OleDbCommand(myQuery, myConnection);
            string LBname;
            try
            {
                myConnection.Open();
                myCommand.ExecuteNonQuery();
                MessageBox.Show("all ok");
                LBname = "ok";

                return LBname;
            }

            catch (Exception ex)
            {
                LBname = "Exception in DBHandler" + ex;
                MessageBox.Show(LBname);
                
                return LBname;
            }

            finally
            {
                myConnection.Close();

            }
        }

        public static string ADDHighScore(string Uname, string HighScore)
        {
            string connString = @" Provider=Microsoft.ACE.OLEDB.12.0;Data Source='U:\Visual Studio 2013\Projects\dice game\dice game\Database.accdb'";
            OleDbConnection myConnection = new OleDbConnection(connString);
            string myQuery = "INSERT INTO Table2( Username, HighScore)  VALUES ( '" + Uname + "' , '" + HighScore + "')";
            OleDbCommand myCommand = new OleDbCommand(myQuery, myConnection);
            string LBname;
            try
            {
                myConnection.Open();
                myCommand.ExecuteNonQuery();
                MessageBox.Show("all ok");
                LBname = "ok";

                return LBname;
            }

            catch (Exception ex)
            {
                LBname = "Exception in DBHandler" + ex;
                MessageBox.Show(LBname);

                return LBname;
            }

            finally
            {
                myConnection.Close();

            }
        }
    }
}
