using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class StudentAuthHelper
    {
        private readonly string _connectionString;

        public StudentAuthHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public bool ValidateUser(int studentId, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(1) FROM RegisterStudent WHERE StudentID = @StudentID AND Password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StudentID", studentId);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                int result = (int)command.ExecuteScalar();
                return result == 1;
            }
        }
    }
}
