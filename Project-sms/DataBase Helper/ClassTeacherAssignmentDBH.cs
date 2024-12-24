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


        public void AddClassTeacherAssignment(Create_ClassTeacherAssignment _ClassTeacherAssignment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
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
}
