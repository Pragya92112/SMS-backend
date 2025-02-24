using System.Data;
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



        public void CreateRole(string roleName)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Roles (RoleName) VALUES (@RoleName)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@RoleName", roleName);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void AssignRoleToAdmin(int adminId, int roleId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Admin SET RoleId = @RoleId WHERE EnrollmentNumber = @AdminId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@RoleId", roleId);
                command.Parameters.AddWithValue("@AdminId", adminId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }




        public bool ValidateUser(string identifier, string password, out string role, out int userId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                bool isNumeric = int.TryParse(identifier, out int identifierInt);

                string query = @"
        SELECT EnrollmentNumber, 'Student' AS Role FROM RegisterStudent 
        WHERE (@IsNumeric = 1 AND EnrollmentNumber = @IdentifierInt OR @IsNumeric = 0 AND Email = @Identifier)
        AND Password = @Password
        UNION
        SELECT EnrollmentNumber, 'Teacher' AS Role FROM AddTeachers 
        WHERE (@IsNumeric = 1 AND EnrollmentNumber = @IdentifierInt OR @IsNumeric = 0 AND Email = @Identifier)
        AND Password = @Password
        UNION
        SELECT EnrollmentNumber, 'Admin' AS Role FROM Admin 
        WHERE (@IsNumeric = 1 AND EnrollmentNumber = @IdentifierInt OR @IsNumeric = 0 AND Email = @Identifier)
        AND Password = @Password";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IsNumeric", SqlDbType.Bit).Value = isNumeric;
                    command.Parameters.Add("@Identifier", SqlDbType.NVarChar, 255).Value = identifier;

                    // Add only if identifier is numeric
                    if (isNumeric)
                    {
                        command.Parameters.Add("@IdentifierInt", SqlDbType.Int).Value = identifierInt;
                    }
                    else
                    {
                        command.Parameters.Add("@IdentifierInt", SqlDbType.Int).Value = DBNull.Value;
                    }

                    command.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = password;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userId = reader.GetInt32(0);
                            role = reader.GetString(1);
                            return true;
                        }
                    }
                }
            }

            role = null;
            userId = 0;
            return false;
        }



        public void SaveRefreshToken(int userId, string role, string refreshToken, DateTime expiryDate)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            INSERT INTO RefreshTokens (UserId, Role, Token, ExpiryDate, IsRevoked, CreatedDate) 
            VALUES (@UserId, @Role, @Token, @ExpiryDate, 0, @CreatedDate)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Role", role);
                command.Parameters.AddWithValue("@Token", refreshToken);
                command.Parameters.AddWithValue("@ExpiryDate", expiryDate);
                command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }



        public bool ValidateRefreshToken(string refreshToken, int userId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT COUNT(1) 
            FROM RefreshTokens 
            WHERE Token = @Token 
              AND UserId = @UserId 
              AND ExpiryDate > GETDATE() 
              AND IsRevoked = 0";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Token", refreshToken);
                command.Parameters.AddWithValue("@UserId", userId);

                connection.Open();
                int result = (int)command.ExecuteScalar();
                return result == 1;
            }
        }



        public void RevokeRefreshToken(string refreshToken)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "UPDATE RefreshTokens SET IsRevoked = 1 WHERE Token = @Token";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Token", refreshToken);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }



    }
}