using Project_sms.Data;
using System.Data;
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
        public List<CreateSubject> GetSubjectByID(int ClassId)
        {
            var subject = new List<CreateSubject>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SubjectId, SubjectName, SubjectCode,SubjectType, ClassId FROM Subjects WHERE ClassId = @ClassId", conn);
                cmd.Parameters.AddWithValue("@ClassId", ClassId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    subject.Add(new CreateSubject
                    {
                        SubjectId = (int)reader["SubjectId"],
                        SubjectName = reader["SubjectName"].ToString(),
                        SubjectCode = reader["SubjectCode"].ToString(),
                        SubjectType = reader["SubjectType"].ToString(),
                        ClassId = (int)reader["ClassId"]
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
                SqlCommand cmd = new SqlCommand("INSERT INTO Subjects (SubjectName, SubjectCode,SubjectType,ClassId) VALUES (@SubjectName, @SubjectCode,@SubjectType,@ClassId)", conn);
                cmd.Parameters.AddWithValue("@SubjectName", subject.SubjectName);
                cmd.Parameters.AddWithValue("@SubjectCode", subject.SubjectCode);
                cmd.Parameters.AddWithValue("@SubjectType", subject.SubjectType);
                cmd.Parameters.AddWithValue("@ClassId", subject.ClassId);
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
                string query = "SELECT SubjectId, SubjectName, SubjectCode, SubjectType, ClassId " +
                               "FROM Subjects WHERE SubjectId = @SubjectId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = SubjectId;

                    conn.Open(); 

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            subject = new CreateSubject
                            {
                                SubjectId = reader.GetInt32(reader.GetOrdinal("SubjectId")),
                                SubjectName = reader["SubjectName"].ToString(),
                                SubjectCode = reader["SubjectCode"].ToString(),
                                SubjectType = reader["SubjectType"].ToString(), // Add this if you use SubjectType.
                                ClassId = reader.GetInt32(reader.GetOrdinal("ClassId"))
                            };
                        }
                    }
                }
            }

            return subject;
        }





        public void UpdateSubject(CreateSubject subject)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Subjects SET SubjectName = @SubjectName,SubjectCode = @SubjectCode,SubjectType=@SubjectType WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", subject.SubjectId);
                cmd.Parameters.AddWithValue("@SubjectName", subject.SubjectName);
                cmd.Parameters.AddWithValue("@SubjectCode", subject.SubjectCode);
                cmd.Parameters.AddWithValue("@SubjectType", subject.SubjectType);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

