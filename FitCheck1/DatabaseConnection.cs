
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    internal class DatabaseConnection
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=FitCheckDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()

        {
            return new SqlConnection(connectionString);


        }

        // Test database connection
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
                return false;
            }
        }
    }
}
    
