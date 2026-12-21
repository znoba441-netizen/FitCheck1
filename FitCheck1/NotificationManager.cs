using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitCheck1
{
    // Handles the notifications of the application.
    // All methods are static, so they are called directly:
    // NotificationManager.AddNotification(...)
    internal class NotificationManager
    {
        // Returns true if the user turned notifications on in the settings.
        // Returns false if they are off or the user does not exist.
        // Throws InvalidOperationException if the database operation fails.
        public static bool AreNotificationsEnabled(int userID)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT NotificationsEnabled
            FROM Users
            WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();

                        // ExecuteScalar returns the first column of the first row (or null)
                        object result = cmd.ExecuteScalar();

                        return result != null &&
                               result != DBNull.Value &&
                               Convert.ToBoolean(result);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not check the notification settings.", ex);
            }
        }

        // Saves a new notification for the user (INSERT into the Notifications table).
        // Throws InvalidOperationException if the database operation fails.
        public static void AddNotification(int userID, string title, string message)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection conn = db.GetConnection())
                {
                    string query = @"
                    INSERT INTO Notifications (UserID, Title, Message)
                    VALUES (@UserID, @Title, @Message)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@Message", message);

                        conn.Open();

                        // Execute INSERT query
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not save the notification.", ex);
            }
        }
    }
}