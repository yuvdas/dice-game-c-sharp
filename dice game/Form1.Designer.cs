namespace dice_game
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxPlayer1Username = new System.Windows.Forms.TextBox();
            this.textBoxPlayer1Password = new System.Windows.Forms.TextBox();
            this.textBoxPlayer2Username = new System.Windows.Forms.TextBox();
            this.textBoxPlayer2Password = new System.Windows.Forms.TextBox();
            this.buttonPlayer1Login = new System.Windows.Forms.Button();
            this.buttonPlayer2Login = new System.Windows.Forms.Button();
            this.buttonPlay = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxCreateAccountPassword = new System.Windows.Forms.TextBox();
            this.textBoxCreateAccountUsername = new System.Windows.Forms.TextBox();
            this.buttonCreateAccount = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxPlayer1Username
            // 
            this.textBoxPlayer1Username.BackColor = System.Drawing.Color.DarkGreen;
            this.textBoxPlayer1Username.ForeColor = System.Drawing.Color.White;
            this.textBoxPlayer1Username.Location = new System.Drawing.Point(12, 25);
            this.textBoxPlayer1Username.Name = "textBoxPlayer1Username";
            this.textBoxPlayer1Username.Size = new System.Drawing.Size(100, 20);
            this.textBoxPlayer1Username.TabIndex = 0;
            // 
            // textBoxPlayer1Password
            // 
            this.textBoxPlayer1Password.BackColor = System.Drawing.Color.DarkGreen;
            this.textBoxPlayer1Password.ForeColor = System.Drawing.Color.White;
            this.textBoxPlayer1Password.ImeMode = System.Windows.Forms.ImeMode.HangulFull;
            this.textBoxPlayer1Password.Location = new System.Drawing.Point(12, 64);
            this.textBoxPlayer1Password.Name = "textBoxPlayer1Password";
            this.textBoxPlayer1Password.PasswordChar = '•';
            this.textBoxPlayer1Password.Size = new System.Drawing.Size(100, 20);
            this.textBoxPlayer1Password.TabIndex = 1;
            // 
            // textBoxPlayer2Username
            // 
            this.textBoxPlayer2Username.BackColor = System.Drawing.Color.DarkGreen;
            this.textBoxPlayer2Username.ForeColor = System.Drawing.Color.White;
            this.textBoxPlayer2Username.Location = new System.Drawing.Point(118, 25);
            this.textBoxPlayer2Username.Name = "textBoxPlayer2Username";
            this.textBoxPlayer2Username.Size = new System.Drawing.Size(100, 20);
            this.textBoxPlayer2Username.TabIndex = 2;
            // 
            // textBoxPlayer2Password
            // 
            this.textBoxPlayer2Password.BackColor = System.Drawing.Color.DarkGreen;
            this.textBoxPlayer2Password.ForeColor = System.Drawing.Color.White;
            this.textBoxPlayer2Password.Location = new System.Drawing.Point(118, 64);
            this.textBoxPlayer2Password.Name = "textBoxPlayer2Password";
            this.textBoxPlayer2Password.PasswordChar = '•';
            this.textBoxPlayer2Password.Size = new System.Drawing.Size(100, 20);
            this.textBoxPlayer2Password.TabIndex = 3;
            // 
            // buttonPlayer1Login
            // 
            this.buttonPlayer1Login.BackColor = System.Drawing.Color.DarkGreen;
            this.buttonPlayer1Login.ForeColor = System.Drawing.Color.White;
            this.buttonPlayer1Login.Location = new System.Drawing.Point(12, 90);
            this.buttonPlayer1Login.Name = "buttonPlayer1Login";
            this.buttonPlayer1Login.Size = new System.Drawing.Size(100, 23);
            this.buttonPlayer1Login.TabIndex = 4;
            this.buttonPlayer1Login.Text = "Player 1 Login";
            this.buttonPlayer1Login.UseVisualStyleBackColor = false;
            this.buttonPlayer1Login.Click += new System.EventHandler(this.buttonPlayer1Login_Click);
            // 
            // buttonPlayer2Login
            // 
            this.buttonPlayer2Login.BackColor = System.Drawing.Color.DarkGreen;
            this.buttonPlayer2Login.ForeColor = System.Drawing.Color.White;
            this.buttonPlayer2Login.Location = new System.Drawing.Point(118, 90);
            this.buttonPlayer2Login.Name = "buttonPlayer2Login";
            this.buttonPlayer2Login.Size = new System.Drawing.Size(100, 23);
            this.buttonPlayer2Login.TabIndex = 5;
            this.buttonPlayer2Login.Text = "Player 2 Login";
            this.buttonPlayer2Login.UseVisualStyleBackColor = false;
            this.buttonPlayer2Login.Click += new System.EventHandler(this.buttonPlayer2Login_Click);
            // 
            // buttonPlay
            // 
            this.buttonPlay.BackColor = System.Drawing.Color.DarkGreen;
            this.buttonPlay.ForeColor = System.Drawing.Color.White;
            this.buttonPlay.Location = new System.Drawing.Point(12, 119);
            this.buttonPlay.Name = "buttonPlay";
            this.buttonPlay.Size = new System.Drawing.Size(100, 23);
            this.buttonPlay.TabIndex = 6;
            this.buttonPlay.Text = "Play";
            this.buttonPlay.UseVisualStyleBackColor = false;
            this.buttonPlay.Click += new System.EventHandler(this.buttonPlay_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = " Player 1 Username     Player 2 Usernname";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(9, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(202, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = " Player 1 Password      Player 2 Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(12, 184);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = " Username                   Password";
            // 
            // textBoxCreateAccountPassword
            // 
            this.textBoxCreateAccountPassword.BackColor = System.Drawing.Color.DarkGreen;
            this.textBoxCreateAccountPassword.ForeColor = System.Drawing.Color.White;
            this.textBoxCreateAccountPassword.Location = new System.Drawing.Point(118, 200);
            this.textBoxCreateAccountPassword.Name = "textBoxCreateAccountPassword";
            this.textBoxCreateAccountPassword.Size = new System.Drawing.Size(100, 20);
            this.textBoxCreateAccountPassword.TabIndex = 10;
            // 
            // textBoxCreateAccountUsername
            // 
            this.textBoxCreateAccountUsername.BackColor = System.Drawing.Color.DarkGreen;
            this.textBoxCreateAccountUsername.ForeColor = System.Drawing.Color.White;
            this.textBoxCreateAccountUsername.Location = new System.Drawing.Point(12, 200);
            this.textBoxCreateAccountUsername.Name = "textBoxCreateAccountUsername";
            this.textBoxCreateAccountUsername.Size = new System.Drawing.Size(100, 20);
            this.textBoxCreateAccountUsername.TabIndex = 9;
            // 
            // buttonCreateAccount
            // 
            this.buttonCreateAccount.BackColor = System.Drawing.Color.DarkGreen;
            this.buttonCreateAccount.ForeColor = System.Drawing.Color.White;
            this.buttonCreateAccount.Location = new System.Drawing.Point(12, 226);
            this.buttonCreateAccount.Name = "buttonCreateAccount";
            this.buttonCreateAccount.Size = new System.Drawing.Size(100, 23);
            this.buttonCreateAccount.TabIndex = 12;
            this.buttonCreateAccount.Text = "Create Account";
            this.buttonCreateAccount.UseVisualStyleBackColor = false;
            this.buttonCreateAccount.Click += new System.EventHandler(this.buttonCreateAccount_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGreen;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.buttonCreateAccount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxCreateAccountPassword);
            this.Controls.Add(this.textBoxCreateAccountUsername);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonPlay);
            this.Controls.Add(this.buttonPlayer2Login);
            this.Controls.Add(this.buttonPlayer1Login);
            this.Controls.Add(this.textBoxPlayer2Password);
            this.Controls.Add(this.textBoxPlayer2Username);
            this.Controls.Add(this.textBoxPlayer1Password);
            this.Controls.Add(this.textBoxPlayer1Username);
            this.Name = "Form1";
            this.Text = "Dice Game";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxPlayer1Username;
        private System.Windows.Forms.TextBox textBoxPlayer1Password;
        private System.Windows.Forms.TextBox textBoxPlayer2Username;
        private System.Windows.Forms.TextBox textBoxPlayer2Password;
        private System.Windows.Forms.Button buttonPlayer1Login;
        private System.Windows.Forms.Button buttonPlayer2Login;
        private System.Windows.Forms.Button buttonPlay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxCreateAccountPassword;
        private System.Windows.Forms.TextBox textBoxCreateAccountUsername;
        private System.Windows.Forms.Button buttonCreateAccount;
    }
}

