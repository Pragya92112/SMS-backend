using Project_sms.Data;
using System.Data.SqlClient;
using static System.Collections.Specialized.BitVector32;

namespace Project_sms.DataBase_Helper
{
    public class SubjectDBH
    {
        private readonly string _connectionString;

        public SubjectDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateSubject> GetSubjectByID(int SectionId)
        {
            var subject = new List<CreateSubject>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SubjectId, SubjectName, SubjectCode, SectionId FROM Subjects WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    subject.Add(new CreateSubject
                    {
                        SubjectId = (int)reader["SubjectId"],
                        SubjectName = reader["SubjectName"].ToString(),
                        SubjectCode = reader["SubjectCode"].ToString(),
                        SectionId = (int)reader["SectionId"]
                    });
                }
            }
            return subject;
        }


        // Method to add a new state
        public void AddSubject(CreateSubject subject)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Subjects (SubjectName, SubjectCode,SectionId) VALUES (@SubjectName, @SubjectCode,@SectionId)", conn);
                cmd.Parameters.AddWithValue("@SubjectName", subject.SubjectName);
                cmd.Parameters.AddWithValue("@SubjectCode", subject.SubjectCode);
                cmd.Parameters.AddWithValue("@SectionId", subject.SectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public void DeleteSubjectById(int SubjectId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Subjects WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", SubjectId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateSubject GetSubjectRowById(int SubjectId)
        {
            CreateSubject subject = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SubjectId,SubjectName,SubjectCode,SectionId FROM Subjects WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", SubjectId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    subject = new CreateSubject
                    {
                        SubjectId = (int)reader["SubjectId"],
                        SubjectName = reader["SubjectName"].ToString(),
                        SubjectCode = reader["SubjectCode"].ToString(),
                        SectionId = (int)reader["SectionId"]
                    };
                }
            }
            return subject;
        }




        public void UpdateSubject(CreateSubject subject)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Subjects SET SubjectName = @SubjectName,SubjectCode = @SubjectCode WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", subject.SubjectId);
                cmd.Parameters.AddWithValue("@SubjectName", subject.SubjectName);
                cmd.Parameters.AddWithValue("@SubjectCode", subject.SubjectCode);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

