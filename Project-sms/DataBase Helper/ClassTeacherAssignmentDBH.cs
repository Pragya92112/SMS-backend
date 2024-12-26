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


        public List<Create_ClassTeacherAssignment> GetCreate_ClassTeacherAssignmentByID(int ClassId, int SectionId, int TeacherId)
        {
            var assignments = new List<Create_ClassTeacherAssignment>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT  ClassId, SectionId, TeacherId " +
                               "FROM ClassTeacherAssignment " +
                               "WHERE ClassId = @ClassId AND SectionId = @SectionId AND TeacherId = @TeacherId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ClassId", ClassId);
                    cmd.Parameters.AddWithValue("@SectionId", SectionId);
                    cmd.Parameters.AddWithValue("@TeacherId", TeacherId);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            assignments.Add(new Create_ClassTeacherAssignment
                            {
                                ClassId = reader.GetInt32(reader.GetOrdinal("ClassId")),
                                SectionId = reader.GetInt32(reader.GetOrdinal("SectionId")),
                                TeacherId = reader.GetInt32(reader.GetOrdinal("TeacherId")) 
                            });
                        }
                    }
                }
            }

            return assignments;
        }


        public void DeleteCreate_ClassTeacherAssignmentById(int AssignmentID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM ClassTeacherAssignment WHERE AssignmentID = @AssignmentID", conn);
                cmd.Parameters.AddWithValue("@AssignmentID", AssignmentID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public Create_ClassTeacherAssignment GetCreate_ClassTeacherAssignmentById(int AssignmentID)
        {
            Create_ClassTeacherAssignment _ClassTeacherAssignment = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ClassId,SectionId,TeacherId FROM ClassTeacherAssignment WHERE AssignmentID = @AssignmentID", conn);
                cmd.Parameters.AddWithValue("@AssignmentID", AssignmentID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    _ClassTeacherAssignment = new Create_ClassTeacherAssignment
                    {
                        ClassId = (int)reader["ClassId"],
                        SectionId = (int)reader["SectionId"],
                        TeacherId = (int)reader["TeacherId"],

                    };
                }
            }
            return _ClassTeacherAssignment;
        }










    }

}
