using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class QuizDBH
    {
        private readonly string _connectionString;

        public QuizDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateQuiz> GetQuizByID(int SectionId)
        {
            var quiz = new List<CreateQuiz>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SubjectId, SubjectName, SubjectCode, SectionId FROM QuizSubject WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    quiz.Add(new CreateQuiz
                    {
                        SubjectId = (int)reader["SubjectId"],
                        SubjectName = reader["SubjectName"].ToString(),
                        SubjectCode = reader["SubjectCode"].ToString(),
                        SectionId = (int)reader["SectionId"]
                    });
                }
            }
            return quiz;
        }


        // Method to add a new state
        public void AddQuiz(CreateQuiz quiz)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO QuizSubject (SubjectName, SubjectCode,SectionId) VALUES (@SubjectName, @SubjectCode,@SectionId)", conn);
                cmd.Parameters.AddWithValue("@SubjectName", quiz.SubjectName);
                cmd.Parameters.AddWithValue("@SubjectCode", quiz.SubjectCode);
                cmd.Parameters.AddWithValue("@SectionId", quiz.SectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteQuizSubjectById(int SectionId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM QuizSubject WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateQuiz GetQuizRowById(int SectionId)
        {
            CreateQuiz quiz = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SubjectId,SubjectName,SubjectCode,SectionId FROM QuizSubject WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    quiz = new CreateQuiz
                    {
                        SubjectId = (int)reader["SubjectId"],
                        SubjectName = reader["SubjectName"].ToString(),
                        SubjectCode = reader["SubjectCode"].ToString(),
                        SectionId = (int)reader["SectionId"]
                    };
                }
            }
            return quiz;
        }




        public void UpdateQuiz(CreateQuiz quiz)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE QuizSubject SET SubjectName = @SubjectName,SubjectCode = @SubjectCode WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", quiz.SectionId);
                cmd.Parameters.AddWithValue("@SubjectName", quiz.SubjectName);
                cmd.Parameters.AddWithValue("@SubjectCode", quiz.SubjectCode);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

