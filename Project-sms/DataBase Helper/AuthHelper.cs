using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class AuthHelper
    {
        private readonly string _connectionString;

        public AuthHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public bool ValidateStudent(int enrollmentNumber, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(1) FROM RegisterStudent WHERE EnrollmentNumber = @EnrollmentNumber AND Password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                int result = (int)command.ExecuteScalar();
                return result == 1;
            }
        }

        public bool ValidateTeacher(int enrollmentNumber, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(1) FROM AddTeachers WHERE EnrollmentNumber = @EnrollmentNumber AND Password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                int result = (int)command.ExecuteScalar();
                return result == 1;
            }
        }


        public bool ValidateAdmin(int enrollmentNumber, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(1) FROM Admin WHERE EnrollmentNumber = @EnrollmentNumber AND Password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                int result = (int)command.ExecuteScalar();
                return result == 1;
            }
        }
    }
}
