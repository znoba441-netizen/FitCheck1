using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    // Change Password page: a logged-in user types the current password and a new one.
    // The checks that need the database are done by the User class.
    public partial class ChangePassword : Form
    {
        private int userID;     // the logged-in user

        public ChangePassword(int userID)
        {
            InitializeComponent();

            this.userID = userID;

            // Hide the typed characters by default
            textboxCurrentPassword.UseSystemPasswordChar = true;
            textboxNewPassword.UseSystemPasswordChar = true;
            textboxConfirmPassword.UseSystemPasswordChar = true;
        }

        // Not used: connected to controls by the designer
        private void guna2Button4_Click(object sender, EventArgs e)
        {
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
        }

        // Save button: validates the input, then changes the password
        private void btnSave_Click(object sender, EventArgs e)
        {
            string currentPassword = textboxCurrentPassword.Text;
            string newPassword = textboxNewPassword.Text;
            string confirmPassword = textboxConfirmPassword.Text;

            // All three fields are required
            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageForm msg = new MessageForm(
                    "Missing Information",
                    "Please fill in all password fields."
                );
                msg.ShowDialog();
                return;
            }

            // Check password requirements
            if (!User.IsPasswordStrong(newPassword))
            {
                MessageForm msg = new MessageForm(
                    "Invalid Password",
                    "Password must contain at least 8 characters, one uppercase letter, one number, and one special character."
                );
                msg.ShowDialog();
                return;
            }

            // The new password and its confirmation must be the same
            if (newPassword != confirmPassword)
            {
                MessageForm msg = new MessageForm(
                    "Password Mismatch",
                    "New password and confirm password do not match."
                );
                msg.ShowDialog();
                return;
            }

            try
            {
                // Create a User object with the user's ID and the current password
                User user = new User();
                user.UserID = userID;
                user.Password = currentPassword;

                // The class checks the current password and runs the UPDATE
                User.ChangePasswordResult result = user.ChangePassword(newPassword);

                // Show the right message for each failure result
                if (result == User.ChangePasswordResult.UserNotFound)
                {
                    MessageBox.Show("User not found.");
                    return;
                }

                if (result == User.ChangePasswordResult.IncorrectCurrentPassword)
                {
                    MessageForm msg = new MessageForm(
                        "Incorrect Password",
                        "Your current password is incorrect."
                    );
                    msg.ShowDialog();
                    return;
                }

                if (result == User.ChangePasswordResult.SameAsCurrentPassword)
                {
                    MessageForm msg = new MessageForm(
                        "Invalid Password",
                        "Your new password must be different from your current password."
                    );
                    msg.ShowDialog();
                    return;
                }
            }
            catch (Exception)
            {
                // The password was not changed
                MessageBox.Show("An error occurred while changing your password.");
                return;
            }

            // The password is changed. A notification failure must not look like a failure.
            try
            {
                NotificationManager.AddNotification(
                    userID,
                    "Password Changed",
                    "Your password has been changed successfully."
                );
            }
            catch (Exception)
            {
                // Ignore: the notification is not essential
            }

            MessageForm success = new MessageForm(
                "Success",
                "Password changed successfully!"
            );

            success.ShowDialog();

            // Clear the fields
            textboxCurrentPassword.Clear();
            textboxNewPassword.Clear();
            textboxConfirmPassword.Clear();
        }

        // Eye buttons: show or hide each password field
        private void btnShowPass1_Click(object sender, EventArgs e)
        {
            textboxCurrentPassword.UseSystemPasswordChar =
                !textboxCurrentPassword.UseSystemPasswordChar;
        }

        private void btnShowPass2_Click(object sender, EventArgs e)
        {
            textboxNewPassword.UseSystemPasswordChar =
                !textboxNewPassword.UseSystemPasswordChar;
        }

        private void btnShowPass3_Click(object sender, EventArgs e)
        {
            textboxConfirmPassword.UseSystemPasswordChar =
                !textboxConfirmPassword.UseSystemPasswordChar;
        }
    }
}