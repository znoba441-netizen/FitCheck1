using System;
using System.Windows.Forms;

namespace FitCheck1
{
    // Login page: the first page of the application.
    // The check of the email and password is done by the User class.
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            // Load the remembered email (only the email is saved, never the password)
            if (!string.IsNullOrEmpty(Properties.Settings.Default.RememberedEmail))
            {
                txtEmail.Text = Properties.Settings.Default.RememberedEmail;
                chkRememberMe.Checked = true;
            }
        }

        // The empty handlers below are connected to controls by the designer.
        // They are not used, but must stay so the designer file still compiles.
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox1_Click(object sender, EventArgs e) { }
        private void textBox1_DragEnter(object sender, DragEventArgs e) { }
        private void textBox1_Enter(object sender, EventArgs e) { }
        private void textBox1_Leave(object sender, EventArgs e) { }
        private void textBox2_Enter(object sender, EventArgs e) { }
        private void textBox2_Leave(object sender, EventArgs e) { }
        private void btnTestConnection_Click(object sender, EventArgs e) { }

        // Login button: checks the input, then logs the user in
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            // Check empty fields
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageForm msg = new MessageForm(
                    "Missing Information!!",
                    "Please enter your email address and password."
                );
                msg.ShowDialog();
                return;
            }

            try
            {
                // Create a User object with the typed email and password
                User user = new User();
                user.Email = email;
                user.Password = password;

                // The class checks the database and compares the password with the stored hash
                if (user.Login())
                {
                    // Remember me: save the email for next time, or clear it
                    if (chkRememberMe.Checked)
                    {
                        Properties.Settings.Default.RememberedEmail = email;
                    }
                    else
                    {
                        Properties.Settings.Default.RememberedEmail = "";
                    }

                    Properties.Settings.Default.Save();

                    MessageForm success = new MessageForm(
                        "Login Successful!!",
                        "You have successfully logged in to your account."
                    );

                    success.ShowDialog();

                    // Open the Dashboard of this user
                    Dashboard dashboard = new Dashboard(user.UserID);
                    dashboard.Show();

                    this.Hide();
                }
                else if (user.EmailNotFound)
                {
                    // No account with this email
                    MessageForm msg = new MessageForm(
                        "Account not found!!",
                        "No account found with this email address."
                    );
                    msg.ShowDialog();
                }
                else
                {
                    // The email exists but the password is wrong
                    MessageForm error = new MessageForm(
                        "Login Failed!!",
                        "The email address or password is incorrect. Please try again."
                    );

                    error.ShowDialog();
                }
            }
            catch (InvalidOperationException)
            {
                // Thrown by the User class when the database operation fails
                MessageBox.Show("Unable to log in. Please check the database connection and try again.");
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred while logging in.");
            }
        }

        // Eye button: shows or hides the password
        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.UseSystemPasswordChar)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        // Forgot Password link: opens the Forgot Password page
        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            ForgotPassword forgot = new ForgotPassword();
            forgot.ShowDialog();
        }

        // Create Account link: opens the Registration page
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();

            this.Hide();
        }
    }
}