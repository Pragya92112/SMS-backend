using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class ClassTeacherAssignmentDBH
    {
        private readonly string _connectionString;

        public ClassTeacherAssignmentDBH(string connectionString)
        {
            _connectionString = connectionString;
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
                SqlCommand cmd = new SqlCommand("INSERT INTO ClassTeacherAssignment (ClassId,SectionId,TeacherId) VALUES ( @ClassId,@SectionId,@TeacherId)", conn);
                
                cmd.Parameters.AddWithValue("@ClassId", _ClassTeacherAssignment.ClassId);
                cmd.Parameters.AddWithValue("@SectionId", _ClassTeacherAssignment.SectionId);
                cmd.Parameters.AddWithValue("@TeacherId", _ClassTeacherAssignment.TeacherId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

  
}
