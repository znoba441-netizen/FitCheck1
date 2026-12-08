using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace FitCheck1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            // Load remembered email
            if (!string.IsNullOrEmpty(Properties.Settings.Default.RememberedEmail))
            {
                txtEmail.Text = Properties.Settings.Default.RememberedEmail;
                chkRememberMe.Checked = true;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_DragEnter(object sender, DragEventArgs e)
        {

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_Leave(object sender, EventArgs e)
        {

        }

        private void textBox2_Enter(object sender, EventArgs e)
        {


        }
        private void textBox2_Leave(object sender, EventArgs e)
        {
            ;
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {


            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            // Check empty fields
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                massage msg = new massage(
                    "Missing Information!!",
                    "Please enter your email address and password."
                );
                msg.ShowDialog();
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT UserID, [Password] FROM Users WHERE Email = @Email";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                massage msg = new massage(
                                    "Account not found!!",
                                    "No account found with this email address."
                                );
                                msg.ShowDialog();
                                return;
                            }

                            int userID = Convert.ToInt32(reader["UserID"]);
                            string storedPassword = reader["Password"].ToString();

                            if (VerifyPassword(password, storedPassword))
                            {
                                if (chkRememberMe.Checked)
                                {
                                    Properties.Settings.Default.RememberedEmail = email;
                                }
                                else
                                {
                                    Properties.Settings.Default.RememberedEmail = "";
                                }

                                Properties.Settings.Default.Save();

                                massage success = new massage(
                                    "Login Successful!!",
                                    "You have successfully logged in to your account."
                                );

                                success.ShowDialog();

                                Dashboard dashboard = new Dashboard(userID);
                                dashboard.Show();

                                this.Hide();
                            }
                            else
                            {
                                massage error = new massage(
                                    "Login Failed!!",
                                    "The email address or password is incorrect. Please try again."
                                );

                                error.ShowDialog();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred while logging in.");
            }
        }


        private bool VerifyPassword(string password, string storedPassword)
        {
            string[] parts = storedPassword.Split('.');

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] storedHash = Convert.FromBase64String(parts[2]);

            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                storedHash.Length
            );

            return CryptographicOperations.FixedTimeEquals(
                enteredHash,
                storedHash
            );
        }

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

        private void btnForgotPassword_Click(object sender, EventArgs e)
        {


            ForgotPassword forgot = new ForgotPassword();
            forgot.ShowDialog();
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();

            this.Hide();
        }
    }
}


