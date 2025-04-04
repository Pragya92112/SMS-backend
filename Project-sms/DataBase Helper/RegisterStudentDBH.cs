using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Project_sms.Data;

namespace Project_sms.DataBase_Helper
{
    public class RegisterStudentDBH
    {
        private readonly string _connectionString;

        public RegisterStudentDBH(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // Public property to expose the connection string
        public string ConnectionString => _connectionString;

        public async Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }

                    await conn.OpenAsync();
                    return await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<DataTable> ExecuteQueryAsync(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        DataTable dataTable = new DataTable();
                        dataTable.Load(reader);
                        return dataTable;
                    }
                }
            }
        }


        public StudentAdmissionReceipt GetStudentAdmissionReceipt(int enrollmentNumber)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
       SELECT 
    rs.EnrollmentNumber,
    rs.StudentName,
    rs.DateOfBirth,
    rs.Gender,
    c.ClassName,
    s.SectionName,
    rs.FathersName,
    rs.Mobile,
    rs.Email,
    rs.Address,
    rs.EnrollmentDate
FROM RegisterStudent rs
INNER JOIN Sections s ON rs.SectionId = s.SectionId
INNER JOIN Classes c ON s.ClassId = c.ClassId
WHERE rs.EnrollmentNumber = @EnrollmentNumber";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new StudentAdmissionReceipt
                        {
                            EnrollmentNumber = (int)reader["EnrollmentNumber"],
                            StudentName = reader["StudentName"].ToString(),
                            DateOfBirth = (DateTime)reader["DateOfBirth"],
                            Gender = reader["Gender"].ToString(),
                            ClassName = reader["ClassName"].ToString(),
                            SectionName = reader["SectionName"].ToString(),
                            Mobile = reader["Mobile"].ToString(),
                            Email = reader["Email"]?.ToString(),
                            EnrollmentDate = (DateTime)reader["EnrollmentDate"],
                            FathersName = reader["FathersName"]?.ToString(),
                            Address = reader["Address"]?.ToString()
                            
                        };
                    }
                }
            }

            return null;
        }


    }
}
