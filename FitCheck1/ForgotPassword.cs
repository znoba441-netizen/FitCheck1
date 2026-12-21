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
    // Forgot Password page: the user enters a registered email, and if it exists
    // the Reset Password page opens. This is a simplified simulation: no real
    // email is sent, because sending email is outside the scope of the project.
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }

        // Not used: connected to a control by the designer
        private void guna2Button2_Click(object sender, EventArgs e)
        {
        }

        // Send button: checks that the email exists, then opens the Reset Password page
        private void btnSendResetLink_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            // The email is required
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageForm msg = new MessageForm(
                    "Missing Information!!",
                    "Please enter your registered email address."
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

                    // Count the users with this email (0 means it is not registered)
                    string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        int count = (int)command.ExecuteScalar();

                        if (count == 0)
                        {
                            MessageForm error = new MessageForm(
                                "Email Not Found!!",
                                "No account found with this email address. Please enter a registered email address."
                            );
                            error.ShowDialog();
                            return;
                        }
                    }
                }

                MessageForm success = new MessageForm(
                    "Reset Link Sent!!",
                    "Your password reset request has been accepted. You can now create a new password."
                );
                success.ShowDialog();

                // Open the page where the user types the new password
                ResetPassword resetForm = new ResetPassword(email);
                resetForm.ShowDialog();
            }
            catch (SqlException)
            {
                // Database problem: tell the user without showing technical details
                MessageBox.Show("Unable to check the email. Please try again.");
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again.");
            }
        }
    }
}