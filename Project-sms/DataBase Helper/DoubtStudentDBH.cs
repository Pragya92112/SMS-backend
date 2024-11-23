using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class DoubtStudentDBH
    {
        private readonly string _connectionString;

        public DoubtStudentDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<DoubtStudent> GetDoubtStudentByID(int EnrollmentNumber)
        {
            var doubts = new List<DoubtStudent>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT DoubtId,DoubtText,CreatedAt,EnrollmentNumber FROM StudentDoubts WHERE EnrollmentNumber = @EnrollmentNumber", conn);
                cmd.Parameters.AddWithValue("@EnrollmentNumber", EnrollmentNumber);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    doubts.Add(new DoubtStudent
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



        public void AddStudentDoubts(DoubtStudent student)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {

                SqlCommand cmd = new SqlCommand("INSERT INTO StudentDoubts (DoubtText, EnrollmentNumber) VALUES (@DoubtText, @EnrollmentNumber)", conn);

                cmd.Parameters.AddWithValue("@DoubtText", student.DoubtText);
                cmd.Parameters.AddWithValue("@EnrollmentNumber", student.EnrollmentNumber);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteStudentDoubtsById(int DoubtId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM StudentDoubts WHERE DoubtId = @DoubtId", conn);
                cmd.Parameters.AddWithValue("@DoubtId", DoubtId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public DoubtStudent GetStudentDoubtsRowById (int DoubtId)
        {
            DoubtStudent doubt = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT DoubtId,DoubtText,CreatedAt,EnrollmentNumber FROM StudentDoubts WHERE DoubtId = @DoubtId", conn);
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




        public void UpdateStudentDoubts (DoubtStudent student)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE StudentDoubts SET DoubtText = @DoubtText WHERE DoubtId = @DoubtId", conn);
                cmd.Parameters.AddWithValue("@DoubtId", student.DoubtId);
                cmd.Parameters.AddWithValue("@DoubtText", student.DoubtText);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
