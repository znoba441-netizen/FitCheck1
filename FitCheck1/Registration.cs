using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    // Registration page: collects the details of a new user, validates them,
    // and creates the account through the User class.
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        // Create Account button: validates the input, then saves the new user
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            // Get values from the text boxes
            string name = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string ageText = txtAge.Text.Trim();
            string gender = cmbGender.Text;

            // Check required fields (age and gender are optional)
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageForm msg = new MessageForm(
                    "Missing Information",
                    "Please fill in all required fields."
                );
                msg.ShowDialog();
                return;
            }

            // Check email format
            if (!User.IsValidEmail(email))
            {
                MessageForm msg = new MessageForm(
                    "Invalid Email!!",
                    "Please enter a valid email address."
                );

                msg.ShowDialog();
                return;
            }

            // Check password requirements
            if (!User.IsPasswordStrong(password))
            {
                MessageForm msg = new MessageForm(
                    "Invalid Password!!",
                    "Password must contain at least 8 characters, one uppercase letter(A-Z), one number(0-9), and one special character(@, #, !)."
                );
                msg.ShowDialog();
                return;
            }

            // Check password confirmation
            if (password != confirmPassword)
            {
                MessageForm msg = new MessageForm(
                    "Password Mismatch",
                    "Password and Confirm Password do not match."
                );
                msg.ShowDialog();
                return;
            }

            // Validate age (optional: only checked when the user typed something)
            int age = 0;

            if (!string.IsNullOrWhiteSpace(ageText) &&
                (!int.TryParse(ageText, out age) || !User.IsValidAge(age)))
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            // Save the user to the database
            try
            {
                // Create a User object and fill it with the form values
                User newUser = new User();
                newUser.Name = name;
                newUser.Email = email;
                newUser.Password = User.HashPassword(password);     // only the hash is stored
                newUser.Age = age;
                newUser.Gender = gender;

                // CreateAccount returns false when the email is already registered
                if (!newUser.CreateAccount())
                {
                    MessageForm msg = new MessageForm(
                        "Email Already Registered!!",
                        "This email is already registered. Please use another email."
                    );

                    msg.ShowDialog();
                    return;
                }

                MessageForm success = new MessageForm(
                    "Registration Successfully!!",
                    "Your account has been created successfully.You can now log in"
                );

                success.ShowDialog();

                // Open the Login page
                Login loginForm = new Login();
                loginForm.Show();

                // Hide the Registration page
                this.Hide();
            }
            catch (Exception ex)
            {
                // The account was not created: tell the user instead of failing silently
                MessageBox.Show("Unable to create the account.\n" + ex.Message);
            }
        }

        // "Already have an account" button: goes to the Login page
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Open the Login page
            Login loginForm = new Login();
            loginForm.Show();

            // Hide the Registration page
            this.Hide();
        }

        // Eye button: shows or hides the password
        private void btnShowPassword2_Click(object sender, EventArgs e)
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

        // Eye button: shows or hides the confirmation password
        private void btnShowPassword3_Click(object sender, EventArgs e)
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