namespace Dashboard_Project
{
    partial class LogIn
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            panel1 = new Panel();
            label1 = new Label();
            AlphaPanel = new Panel();
            pictureBox1 = new PictureBox();
            label7 = new Label();
            label6 = new Label();
            btnSignUp = new Button();
            label5 = new Label();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            label4 = new Label();
            txtPassword = new TextBox();
            label3 = new Label();
            txtEmail = new TextBox();
            label2 = new Label();
            panel1.SuspendLayout();
            AlphaPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(label1);
            panel1.Controls.Add(AlphaPanel);
            panel1.ForeColor = SystemColors.ControlLightLight;
            panel1.Location = new Point(-380, -23);
            panel1.Name = "panel1";
            panel1.Size = new Size(1380, 636);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Sylfaen", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(702, 49);
            label1.Name = "label1";
            label1.Size = new Size(316, 31);
            label1.TabIndex = 1;
            label1.Text = "Online Hotel Booking Login";
            // 
            // AlphaPanel
            // 
            AlphaPanel.BackColor = Color.Transparent;
            AlphaPanel.Controls.Add(pictureBox1);
            AlphaPanel.Controls.Add(label7);
            AlphaPanel.Controls.Add(label6);
            AlphaPanel.Controls.Add(btnSignUp);
            AlphaPanel.Controls.Add(label5);
            AlphaPanel.Controls.Add(chkShowPassword);
            AlphaPanel.Controls.Add(btnLogin);
            AlphaPanel.Controls.Add(label4);
            AlphaPanel.Controls.Add(txtPassword);
            AlphaPanel.Controls.Add(label3);
            AlphaPanel.Controls.Add(txtEmail);
            AlphaPanel.Controls.Add(label2);
            AlphaPanel.Location = new Point(436, 107);
            AlphaPanel.Name = "AlphaPanel";
            AlphaPanel.Size = new Size(831, 439);
            AlphaPanel.TabIndex = 0;
            AlphaPanel.Paint += panel2_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(17, 71);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(272, 335);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(295, 193);
            label7.Name = "label7";
            label7.Size = new Size(39, 25);
            label7.TabIndex = 9;
            label7.Text = " 🔐";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(295, 125);
            label6.Name = "label6";
            label6.Size = new Size(39, 25);
            label6.TabIndex = 8;
            label6.Text = " 👤";
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.FromArgb(40, 167, 69);
            btnSignUp.FlatAppearance.BorderSize = 0;
            btnSignUp.FlatStyle = FlatStyle.Flat;
            btnSignUp.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignUp.Location = new Point(365, 348);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(380, 37);
            btnSignUp.TabIndex = 7;
            btnSignUp.Text = "Sign up";
            btnSignUp.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(541, 324);
            label5.Name = "label5";
            label5.Size = new Size(26, 21);
            label5.TabIndex = 6;
            label5.Text = "or";
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkShowPassword.ForeColor = Color.White;
            chkShowPassword.Location = new Point(299, 232);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(133, 24);
            chkShowPassword.TabIndex = 5;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(46, 117, 182);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(299, 284);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(507, 37);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Sylfaen", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(492, 35);
            label4.Name = "label4";
            label4.Size = new Size(150, 31);
            label4.TabIndex = 2;
            label4.Text = "Sign In Here";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(338, 193);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.PlaceholderText = "Enter Password";
            txtPassword.Size = new Size(468, 29);
            txtPassword.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(299, 172);
            label3.Name = "label3";
            label3.Size = new Size(107, 21);
            label3.TabIndex = 2;
            label3.Text = "PASSWORD:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(338, 123);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter Email";
            txtEmail.Size = new Size(468, 29);
            txtEmail.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(302, 102);
            label2.Name = "label2";
            label2.Size = new Size(67, 21);
            label2.TabIndex = 0;
            label2.Text = "EMAIL:";
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 573);
            Controls.Add(panel1);
            Name = "LogIn";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            AlphaPanel.ResumeLayout(false);
            AlphaPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel AlphaPanel;
        private TextBox txtPassword;
        private Label label3;
        private TextBox txtEmail;
        private Label label2;
        private Label label4;
        private Button btnLogin;
        private CheckBox chkShowPassword;
        private Button btnSignUp;
        private Label label5;
        private Label label6;
        private Label label7;
        private PictureBox pictureBox1;
    }
}
