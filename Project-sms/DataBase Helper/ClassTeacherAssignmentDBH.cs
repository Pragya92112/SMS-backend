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

    }

}
