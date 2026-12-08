using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using System.Linq;


namespace FitCheck1
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {


            // Get values from textboxes
            string name = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string ageText = txtAge.Text.Trim();
            string gender = cmbGender.Text;

            // Check empty fields
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                massage msg = new massage(
                    "Missing Information",
                    "Please fill in all required fields."
                );
                msg.ShowDialog();
                return;
            }

            // Check email format
            try
            {
                var emailAddress = new System.Net.Mail.MailAddress(email);

                if (emailAddress.Address != email)
                    throw new FormatException();
            }
            catch (FormatException)
            {
                massage msg = new massage(
                    "Invalid Email!!",
                    "Please enter a valid email address."
                );

                msg.ShowDialog();
                return;
            }
            // Check password requirements
            if (password.Length < 8 ||
                !password.Any(char.IsUpper) ||
                !password.Any(char.IsDigit) ||
                !password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                massage msg = new massage(
                 "Invalid Password!!",
                 "Password must contain at least 8 characters, one uppercase letter(A-Z), one number(0-9), and one special character(@, #, !)."

    );
                msg.ShowDialog();
                return;
            }
            // Check password confirmation
            if (password != confirmPassword)
            {
                massage msg = new massage(
                    "Password Mismatch",
                    "Password and Confirm Password do not match."
                );
                msg.ShowDialog();
                return;
            }

            // Validate age
            int age = 0;

            if (!string.IsNullOrWhiteSpace(ageText) &&
                !int.TryParse(ageText, out age))
            {

                return;
            }

            // Hash password
            string hashedPassword = HashPassword(password);

            // Save user to database
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();
                    // Check if email already exists
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Email", email);

                        int count = (int)checkCommand.ExecuteScalar();

                        if (count > 0)
                        {
                            massage msg = new massage(
                                "Email Already Registered!!",
                                "This email is already registered. Please use another email."
                            );

                            msg.ShowDialog();
                            return;
                        }
                    }
                    string query = @"INSERT INTO Users
                ([Name], Age, Email, [Password], Gender)
                VALUES
                (@Name, @Age, @Email, @Password, @Gender)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", hashedPassword);

                        command.Parameters.Add("@Age", SqlDbType.Int).Value =
                            string.IsNullOrWhiteSpace(ageText)
                            ? DBNull.Value : age;

                        command.Parameters.Add("@Gender", SqlDbType.NVarChar, 20).Value =
                            string.IsNullOrWhiteSpace(gender)
                            ? DBNull.Value : gender;

                        command.ExecuteNonQuery();
                    }
                }

                massage success = new massage(
                    "Registration Successfully!!",
                    "Your account has been created successfully.You can now log in"
                );



                success.ShowDialog();

                // Open Login Form
                Login loginForm = new Login();
                loginForm.Show();

                // Hide Registration Form
                this.Hide();
            }
            catch (SqlException)
            {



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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Open Login Form
            Login loginForm = new Login();
            loginForm.Show();

            // Hide Registration Form
            this.Hide();
        }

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

        private void btnShowPassword3_Click(object sender, EventArgs e)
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
    }
}
