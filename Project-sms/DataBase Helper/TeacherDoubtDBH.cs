using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class TeacherDoubtDBH
    {
        private readonly string _connectionString;

        public TeacherDoubtDBH (string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateTeacherDoubt> GetDoubtTeacherByID(int EnrollmentNumber)
        {
            var doubts = new List<CreateTeacherDoubt>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT DoubtId,DoubtText,CreatedAt,EnrollmentNumber FROM TeacherDoubts WHERE EnrollmentNumber = @EnrollmentNumber", conn);
                cmd.Parameters.AddWithValue("@EnrollmentNumber", EnrollmentNumber);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    doubts.Add(new CreateTeacherDoubt
                    {
                        DoubtId = (int)reader["DoubtId"],
                        DoubtText = reader["DoubtText"].ToString(),
                        CreatedAt = reader["CreatedAt"].ToString(),
                        EnrollmentNumber = (int)reader["EnrollmentNumber"]
                    });
                }
            }
            return doubts;
        }



        public void AddTeacherDoubts(CreateTeacherDoubt teacherDoubt)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {

                SqlCommand cmd = new SqlCommand("INSERT INTO TeacherDoubts (DoubtText, EnrollmentNumber) VALUES (@DoubtText, @EnrollmentNumber)", conn);

                cmd.Parameters.AddWithValue("@DoubtText", teacherDoubt.DoubtText);
                cmd.Parameters.AddWithValue("@EnrollmentNumber", teacherDoubt.EnrollmentNumber);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteTeacherDoubtsById(int DoubtId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM TeacherDoubts WHERE DoubtId = @DoubtId", conn);
                cmd.Parameters.AddWithValue("@DoubtId", DoubtId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public DoubtStudent GetTeacherDoubtsRowById(int DoubtId)
        {
            DoubtStudent doubt = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT DoubtId,DoubtText,CreatedAt,EnrollmentNumber FROM TeacherDoubts WHERE DoubtId = @DoubtId", conn);
                cmd.Parameters.AddWithValue("@DoubtId", DoubtId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    doubt = new DoubtStudent
                    {
                        DoubtId = (int)reader["DoubtId"],
                        DoubtText = reader["DoubtText"].ToString(),
                        CreatedAt = reader["CreatedAt"].ToString(),
                        EnrollmentNumber = (int)reader["EnrollmentNumber"]
                    };
                }
            }
            return doubt;
        }




        public void UpdateTeacherDoubts(CreateTeacherDoubt teacherDoubt)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE TeacherDoubts SET DoubtText = @DoubtText WHERE DoubtId = @DoubtId", conn);
                cmd.Parameters.AddWithValue("@DoubtId", teacherDoubt.DoubtId);
                cmd.Parameters.AddWithValue("@DoubtText", teacherDoubt.DoubtText);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
