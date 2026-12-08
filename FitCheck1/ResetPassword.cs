using FitCheck1;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    public partial class ResetPassword : Form
    {
        private string resetEmail;

        public ResetPassword(string email)
        {
            InitializeComponent();
            resetEmail = email;
        }


        private void btnResetPassword_Click(object sender, EventArgs e)
        {

            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                massage msg = new massage(
                    "Missing Information!!",
                    "Please enter and confirm your new password."
                );
                msg.ShowDialog();
                return;
            }

            if (newPassword != confirmPassword)
            {
                massage error = new massage(
                    "Password Mismatch!!",
                    "The new password and confirmation password do not match. Please try again."
                );
                error.ShowDialog();
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "UPDATE Users SET [Password] = @Password WHERE Email = @Email";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Password", HashPassword(newPassword));
                        command.Parameters.AddWithValue("@Email", resetEmail);

                        int rows = command.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            massage success = new massage(
                                "Password Reset Successful!!",
                                "Your password has been reset successfully. You can now log in using your new password."
                            );
                            success.ShowDialog();

                            this.Close();
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again.");
            }
        }
        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32
            );

            return $"600000.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }
        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();

            this.Close();
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.UseSystemPasswordChar)
            {
                txtNewPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtNewPassword.UseSystemPasswordChar = true;
            }
        }

        private void btnShowConfirmPassword_Click(object sender, EventArgs e)
        {
            if (txtConfirmPassword.UseSystemPasswordChar)
            {
                txtConfirmPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtConfirmPassword.UseSystemPasswordChar = true;
            }
        }

    }
}
