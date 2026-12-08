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
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void btnSendResetLink_Click(object sender, EventArgs e)
        {
       
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                massage msg = new massage(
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

                    string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        int count = (int)command.ExecuteScalar();

                        if (count == 0)
                        {
                            massage error = new massage(
                                "Email Not Found!!",
                                "No account found with this email address. Please enter a registered email address."
                            );
                            error.ShowDialog();
                            return;
                        }
                    }
                }

                massage success = new massage(
                    "Reset Link Sent!!",
                    "Your password reset request has been accepted. You can now create a new password."
                );
                success.ShowDialog();

                ResetPassword resetForm = new ResetPassword(email);
                resetForm.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again.");
            }
        }

    }
}
