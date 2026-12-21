using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FitCheck1
{
    // Represents a user account and handles registration, login, profile update
    // and password change. It also holds static helper methods for the validation
    // and hashing rules, so those rules exist in one place.
    public class User
    {
        // ---------- Constants (named values instead of "magic numbers") ----------
        private const int MinPasswordLength = 8;        // minimum password length
        private const int HashIterations = 600000;      // PBKDF2 iterations: more = harder to attack
        private const int MaxAge = 120;                 // maximum accepted age

        // ---------- Attributes (one per column in the Users table) ----------
        public int UserID;
        public string Name;
        public int Age;
        public string Email;
        public string Password;
        public string Gender;

        // ---------- Properties ----------

        // Associations: one user has many clothing items and many outfits
        public List<ClothingItem> ClothingItems { get; set; }
         = new List<ClothingItem>();

        public List<Outfit> Outfits { get; set; }
            = new List<Outfit>();

        public ClothingItem ClothingItem
        {
            get => default;
            set
            {
            }
        }

        public Outfit Outfit
        {
            get => default;
            set
            {
            }
        }

        // Set by Login(): true when no account exists with this email.
        // The form can read it, but only this class can change it.
        public bool EmailNotFound { get; private set; }

        // Reason why ChangePassword() succeeded or failed
        public enum ChangePasswordResult
        {
            Success,
            UserNotFound,
            IncorrectCurrentPassword,
            SameAsCurrentPassword
        }

        // ---------- Static helper methods ----------

        // Checks: at least 8 characters, an uppercase letter, a digit and a special character
        public static bool IsPasswordStrong(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return false;
            }

            return password.Length >= MinPasswordLength
                && password.Any(char.IsUpper)
                && password.Any(char.IsDigit)
                && password.Any(ch => !char.IsLetterOrDigit(ch));
        }

        // Checks the basic shape of an email: text, one @, and a domain with a dot (e.g. sara@gmail.com).
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim();

            // No spaces allowed
            if (email.Contains(" "))
                return false;

            // Exactly one @, and something before it
            int at = email.IndexOf('@');
            if (at <= 0 || at != email.LastIndexOf('@'))
                return false;

            // The domain must contain a dot that is not first or last
            string domain = email.Substring(at + 1);
            int dot = domain.LastIndexOf('.');

            return dot > 0 && dot < domain.Length - 1;
        }

        // An age is valid when it is greater than 0 and not above MaxAge
        public static bool IsValidAge(int age)
        {
            return age > 0 && age <= MaxAge;
        }

        // Turns a password into a salted PBKDF2 hash. The format is:
        // iterations.salt.hash (the salt and hash are stored as Base64 text)
        public static string HashPassword(string password)
        {
            // A random salt makes the same password give a different hash each time
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                HashIterations,
                HashAlgorithmName.SHA256,
                32
            );

            return $"{HashIterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        // Checks a typed password against a stored hash.
        // It hashes the typed password with the same salt and compares the two hashes.
        // A damaged or missing stored hash returns false instead of crashing.
        public static bool VerifyPassword(string password, string storedPassword)
        {
            if (password == null || string.IsNullOrEmpty(storedPassword))
            {
                return false;
            }

            try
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

                // Compares in fixed time, so the comparison does not leak information
                return CryptographicOperations.FixedTimeEquals(enteredHash, storedHash);
            }
            catch (FormatException)
            {
                return false;   // the stored text is not in the expected format
            }
            catch (IndexOutOfRangeException)
            {
                return false;   // the stored text does not have three parts
            }
            catch (OverflowException)
            {
                return false;   // the iterations number is too large
            }
            catch (ArgumentException)
            {
                return false;   // a value is not valid for the hashing method
            }
        }

        // ---------- Account methods ----------

        // Creates the account (INSERT). Returns false if the email is already registered.
        // The Password field must already contain the hash, not the plain password.
        // Throws InvalidOperationException if the database operation fails.
        public bool CreateAccount()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    // Check if the email already exists
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Email", Email);

                        int count = (int)checkCommand.ExecuteScalar();

                        if (count > 0)
                        {
                            return false;
                        }
                    }

                    string query = @"INSERT INTO Users
            ([Name], Age, Email, [Password], Gender)
            VALUES
            (@Name, @Age, @Email, @Password, @Gender)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@Email", Email);
                        command.Parameters.AddWithValue("@Password", Password);

                        // Optional fields are stored as NULL when empty
                        command.Parameters.Add("@Age", SqlDbType.Int).Value =
                            Age > 0 ? (object)Age : DBNull.Value;

                        command.Parameters.Add("@Gender", SqlDbType.NVarChar, 20).Value =
                            string.IsNullOrWhiteSpace(Gender) ? (object)DBNull.Value : Gender;

                        command.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not create the account.", ex);
            }
        }

        // Checks Email and Password (typed by the user) against the database.
        // On success it fills UserID and returns true.
        // If no account has this email, it sets EmailNotFound and returns false.
        // Throws InvalidOperationException if the database operation fails.
        public bool Login()
        {
            EmailNotFound = false;

            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT UserID, [Password] FROM Users WHERE Email = @Email";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", Email);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // No row means no account with this email
                            if (!reader.Read())
                            {
                                EmailNotFound = true;
                                return false;
                            }

                            string storedPassword = reader["Password"].ToString();

                            // Compare the typed password with the stored hash
                            if (!VerifyPassword(Password, storedPassword))
                            {
                                return false;
                            }

                            UserID = Convert.ToInt32(reader["UserID"]);
                            return true;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not log in.", ex);
            }
        }

        // Updates the user's name, email, age and gender (UPDATE).
        // Returns false if no user was found.
        // Throws InvalidOperationException if the database operation fails.
        public bool UpdateAccountDetails()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            UPDATE Users
            SET Name = @Name,
                Email = @Email,
                Age = @Age,
                Gender = @Gender
            WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);

                        // Optional fields are stored as NULL when empty
                        cmd.Parameters.Add("@Age", SqlDbType.Int).Value =
                            Age > 0 ? (object)Age : DBNull.Value;

                        cmd.Parameters.AddWithValue(
                            "@Gender",
                            string.IsNullOrWhiteSpace(Gender) ? (object)DBNull.Value : Gender
                        );

                        cmd.Parameters.AddWithValue("@UserID", UserID);

                        con.Open();

                        // rows = number of updated rows; 0 means the user was not found
                        int rows = cmd.ExecuteNonQuery();

                        return rows > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not update the account details.", ex);
            }
        }

        // Changes the password. The Password field holds the current password
        // typed by the user, and newPassword is the new one.
        // Returns a result code so the form can show the right message.
        // Throws InvalidOperationException if the database operation fails.
        public ChangePasswordResult ChangePassword(string newPassword)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                    // Read the stored hash of this user
                    string query = "SELECT [Password] FROM Users WHERE UserID = @UserID";

                    string storedPassword;

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", UserID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            return ChangePasswordResult.UserNotFound;
                        }

                        storedPassword = result.ToString();
                    }

                    // The current password must be correct
                    if (!VerifyPassword(Password, storedPassword))
                    {
                        return ChangePasswordResult.IncorrectCurrentPassword;
                    }

                    // The new password must be different from the current one
                    if (VerifyPassword(newPassword, storedPassword))
                    {
                        return ChangePasswordResult.SameAsCurrentPassword;
                    }

                    string updateQuery = @"
            UPDATE Users
            SET [Password] = @Password
            WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        // Only the hash of the new password is stored
                        cmd.Parameters.AddWithValue("@Password", HashPassword(newPassword));
                        cmd.Parameters.AddWithValue("@UserID", UserID);

                        cmd.ExecuteNonQuery();
                    }

                    return ChangePasswordResult.Success;
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not change the password.", ex);
            }
        }

        // Association with NotificationManager (generated from the class diagram)
        internal NotificationManager NotificationManager
        {
            get => default;
            set
            {
            }
        }
    }
}