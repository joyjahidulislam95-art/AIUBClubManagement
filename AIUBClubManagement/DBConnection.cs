using Microsoft.Data.SqlClient;

namespace AIUBClubManagement
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = @"Data Source=LAPTOP-QG4G51F0\SQLEXPRESS01;Initial Catalog=ClubDB;Integrated Security=True;TrustServerCertificate=True;";

            SqlConnection con = new SqlConnection(connectionString);

            return con;
        }
    }
}