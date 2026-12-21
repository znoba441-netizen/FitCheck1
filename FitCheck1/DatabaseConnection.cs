using System;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    // Creates the connection to the FitCheckDB database (SQL Server LocalDB).
    // All classes and forms get their connection from here, so the
    // connection string exists in one place only.
    internal class DatabaseConnection
    {
        // Integrated Security = the Windows account is used, so no password is stored in the code
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=FitCheckDB;Integrated Security=True;TrustServerCertificate=True;";

        // Returns a new connection (not opened yet).
        // The caller opens it with Open() and closes it with a using block.
        // Throws InvalidOperationException if the connection string is not valid.
        public SqlConnection GetConnection()
        {
            try
            {
                return new SqlConnection(connectionString);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException("The database connection settings are not valid.", ex);
            }
        }

        // Tests the database connection.
        // Returns true if the connection opens, false if it fails.
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                // Any problem (server stopped, database missing...) means the test failed
                return false;
            }
        }
    }
}