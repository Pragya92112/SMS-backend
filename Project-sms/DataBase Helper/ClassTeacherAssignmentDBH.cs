using Project_sms.Data;
using System.Collections.Generic;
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

        public string AddClassTeacherAssignment(Create_ClassTeacherAssignment _ClassTeacherAssignment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string checkSectionQuery = "SELECT COUNT(*) FROM ClassTeacherAssignment WHERE SectionId = @SectionId";
                SqlCommand checkSectionCmd = new SqlCommand(checkSectionQuery, conn);
                checkSectionCmd.Parameters.AddWithValue("@SectionId", _ClassTeacherAssignment.SectionId);
                int sectionCount = (int)checkSectionCmd.ExecuteScalar();

                if (sectionCount > 0)
                {
                    return "Class teacher is already assigned to this section.";
                }

                string checkTeacherQuery = "SELECT COUNT(*) FROM ClassTeacherAssignment WHERE TeacherId = @TeacherId";
                SqlCommand checkTeacherCmd = new SqlCommand(checkTeacherQuery, conn);
                checkTeacherCmd.Parameters.AddWithValue("@TeacherId", _ClassTeacherAssignment.TeacherId);
                int teacherCount = (int)checkTeacherCmd.ExecuteScalar();

                if (teacherCount > 0)
                {
                    return "Class teacher is already assigned to another class.";
                }

                string insertQuery = "INSERT INTO ClassTeacherAssignment (ClassId, SectionId, TeacherId) VALUES (@ClassId, @SectionId, @TeacherId)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@ClassId", _ClassTeacherAssignment.ClassId);
                insertCmd.Parameters.AddWithValue("@SectionId", _ClassTeacherAssignment.SectionId);
                insertCmd.Parameters.AddWithValue("@TeacherId", _ClassTeacherAssignment.TeacherId);
                insertCmd.ExecuteNonQuery();

                return "Class teacher assignment added successfully.";
            }
        }

        public string UpdateClassTeacherAssignment(int id, Create_ClassTeacherAssignment _ClassTeacherAssignment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                
                string checkTeacherExistsQuery = "SELECT COUNT(*) FROM AddTeachers WHERE EnrollmentNumber = @TeacherId";
                SqlCommand checkTeacherExistsCmd = new SqlCommand(checkTeacherExistsQuery, conn);
                checkTeacherExistsCmd.Parameters.AddWithValue("@TeacherId", _ClassTeacherAssignment.TeacherId);
                int teacherExists = (int)checkTeacherExistsCmd.ExecuteScalar();

                if (teacherExists == 0)
                {
                    return "The specified teacher does not exist.";
                }

                
                string checkTeacherQuery = @"
            SELECT COUNT(*) 
            FROM ClassTeacherAssignment 
            WHERE TeacherId = @TeacherId AND AssignmentID != @Id";
                SqlCommand checkTeacherCmd = new SqlCommand(checkTeacherQuery, conn);
                checkTeacherCmd.Parameters.AddWithValue("@TeacherId", _ClassTeacherAssignment.TeacherId);
                checkTeacherCmd.Parameters.AddWithValue("@Id", id);
                int teacherCount = (int)checkTeacherCmd.ExecuteScalar();

                if (teacherCount > 0)
                {
                    return "This teacher is already assigned to another section.";
                }

               
                string updateQuery = @"
            UPDATE ClassTeacherAssignment 
            SET ClassId = @ClassId, SectionId = @SectionId, TeacherId = @TeacherId 
            WHERE AssignmentID = @Id";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@ClassId", _ClassTeacherAssignment.ClassId);
                updateCmd.Parameters.AddWithValue("@SectionId", _ClassTeacherAssignment.SectionId);
                updateCmd.Parameters.AddWithValue("@TeacherId", _ClassTeacherAssignment.TeacherId);
                updateCmd.Parameters.AddWithValue("@Id", id);

                int rowsAffected = updateCmd.ExecuteNonQuery();

                return rowsAffected > 0 ? "Class teacher assignment updated successfully." : "Assignment not found.";
            }
        }



        public string DeleteClassTeacherAssignment(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "DELETE FROM ClassTeacherAssignment WHERE AssignmentID = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0 ? "Class teacher assignment deleted successfully." : "Assignment not found.";
            }
        }

        public Create_ClassTeacherAssignment GetClassTeacherAssignmentById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM ClassTeacherAssignment WHERE AssignmentID = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Create_ClassTeacherAssignment
                        {
                            AssignmentID = (int)reader["AssignmentID"],
                            ClassId = (int)reader["ClassId"],
                            SectionId = (int)reader["SectionId"],
                            TeacherId = (int)reader["TeacherId"]
                        };
                    }
                }

                return null;
            }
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


    }
}
