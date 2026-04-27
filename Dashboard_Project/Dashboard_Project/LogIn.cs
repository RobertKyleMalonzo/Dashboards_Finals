using System.Text.RegularExpressions;

namespace Dashboard_Project
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
            AlphaPanel.BackColor = Color.FromArgb(100, 0, 0, 0);
            label2.BackColor = Color.Transparent;
            label3.BackColor = Color.Transparent;
            chkShowPassword.BackColor = Color.Transparent;
            label5.BackColor = Color.Transparent;
            pictureBox1.BackColor = Color.Transparent;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {


        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            // Validate email and password fields//
            if (string.IsNullOrEmpty(email))
            {

                MessageBox.Show("Please enter email");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {

                MessageBox.Show("Please enter password");
                return;
            }

            // Validate email format using regular expression//
            if (!Regex.IsMatch(email, pattern))
            {
                MessageBox.Show("Invalid email format.");
            }

            // Check if email and password are empty//
            if (email == "" | password == "")
            {

                MessageBox.Show("Please enter email or pasword");
                return;
            }










        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Show or hide password based on the checkbox state//
            if (chkShowPassword.Checked)
            {

                txtPassword.PasswordChar = '\0';
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.PasswordChar = '*';
                txtPassword.UseSystemPasswordChar = true;
            }
        }
    }
}
