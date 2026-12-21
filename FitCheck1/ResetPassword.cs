using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    // Reset Password page: opened after the user enters a registered email in
    // Forgot Password. The user types a new password, and it is saved as a hash.
    public partial class ResetPassword : Form
    {
        private string resetEmail;      // the registered email whose password is reset

        public ResetPassword(string email)
        {
            InitializeComponent();
            resetEmail = email;
        }

        // Reset button: validates the new password, then saves its hash
        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Both fields are required
            if (string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageForm msg = new MessageForm(
                    "Missing Information!!",
                    "Please enter and confirm your new password."
                );
                msg.ShowDialog();
                return;
            }

            // The two passwords must be the same
            if (newPassword != confirmPassword)
            {
                MessageForm error = new MessageForm(
                    "Password Mismatch!!",
                    "The new password and confirmation password do not match. Please try again."
                );
                error.ShowDialog();
                return;
            }

            // The new password must follow the same rules as in registration
            if (!User.IsPasswordStrong(newPassword))
            {
                MessageForm msg = new MessageForm(
                    "Invalid Password!!",
                    "Password must contain at least 8 characters, one uppercase letter, one number, and one special character."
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

                    string query = "UPDATE Users SET [Password] = @Password WHERE Email = @Email";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Only the hash of the new password is stored
                        command.Parameters.AddWithValue("@Password", User.HashPassword(newPassword));
                        command.Parameters.AddWithValue("@Email", resetEmail);

                        // rows = number of updated users; 0 means the email was not found
                        int rows = command.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageForm success = new MessageForm(
                                "Password Reset Successful!!",
                                "Your password has been reset successfully. You can now log in using your new password."
                            );
                            success.ShowDialog();

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No account was found for this email.");
                        }
                    }
                }
            }
            catch (SqlException)
            {
                // Database problem: tell the user without showing technical details
                MessageBox.Show("Unable to reset the password. Please try again.");
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again.");
            }
        }

        // Back button: returns to the Login page
        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();

            this.Close();
        }

        // Eye button: shows or hides the new password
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

        // Eye button: shows or hides the confirmation password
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