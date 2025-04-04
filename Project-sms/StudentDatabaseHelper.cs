using Project_sms.Data;
using System.Data;
using System.Data.SqlClient;

namespace Project_sms
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Dictionary<string, object>>> GetDataAsync(string query)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        var result = new List<Dictionary<string, object>>();
                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }
                            result.Add(row);
                        }
                        return result;
                    }
                }
            }
        }


        public async Task<bool> ExecuteNonQueryAsync(string query, Dictionary<string, object> parameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }

                        int affectedRows = await command.ExecuteNonQueryAsync();
                        return affectedRows > 0;
                    }
                }
            }
            catch
            {
                // Log or handle the exception as necessary
                return false;
            }
        }


            // Get Student By Id
        public async Task<CreateStudent> GetDataByIdAsync(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var student = new CreateStudent
                            {
                                //EnrollmentNo = reader.GetInt32(reader.GetOrdinal("EnrollmentNo")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Age = reader.GetOrdinal("Age"),
                                Class = reader.GetString(reader.GetOrdinal("Class")),
                                Section = reader.GetString(reader.GetOrdinal("Section")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                Mobile = reader.GetString(reader.GetOrdinal("mobile")),
                                FatherName = reader.GetString(reader.GetOrdinal("FathersName"))
                            };

                            return student;
                        }
                    }
                }
            }
            return null;
        }

        internal DataTable ExecuteStoredProcedure(string v, SqlParameter[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
