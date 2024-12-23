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
                SqlCommand cmd = new SqlCommand("INSERT INTO ClassTeacherAssignment (AssignmentID, ClassId,SectionId,TeacherId,AssignedDate) VALUES (@AssignmentID, @ClassId,@SectionId,@TeacherId,@AssignedDate)", conn);
                cmd.Parameters.AddWithValue("@AssignmentID", _ClassTeacherAssignment.AssignmentID);
                cmd.Parameters.AddWithValue("@ClassId", _ClassTeacherAssignment.ClassId);
                cmd.Parameters.AddWithValue("@SectionId", _ClassTeacherAssignment.SectionId);
                cmd.Parameters.AddWithValue("@TeacherId", _ClassTeacherAssignment.TeacherId);
                cmd.Parameters.AddWithValue("@AssignedDate", _ClassTeacherAssignment.AssignedDate);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
