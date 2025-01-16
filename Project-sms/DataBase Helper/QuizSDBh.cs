using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class QuizSDBh
    {
        private readonly string _connectionString;

        public QuizSDBh(string connectionString)
        {
            _connectionString = connectionString;
        }

       
        public List<CreateQuizS> GetQuizSByID(int SubjectId)
        {
            var quiz = new List<CreateQuizS>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT QuizID, QuizTitle, QuizDescription, SubjectId FROM QuizDescription WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", SubjectId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    quiz.Add(new CreateQuizS
                    {
                        QuizID = (int)reader["QuizID"],
                        QuizTitle = reader["QuizTitle"].ToString(),
                        QuizDescription = reader["QuizDescription"].ToString(),
                        SubjectId = (int)reader["SubjectId"]
                    });
                }
            }
            return quiz;
        }


      
        public void AddQuizS(CreateQuizS quiz)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO QuizDescription (QuizTitle, QuizDescription,SubjectId) VALUES (@QuizTitle, @QuizDescription,@SubjectId)", conn);
                cmd.Parameters.AddWithValue("@QuizTitle", quiz.QuizTitle);
                cmd.Parameters.AddWithValue("@QuizDescription", quiz.QuizDescription);
                cmd.Parameters.AddWithValue("@SubjectId", quiz.SubjectId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteQuizSById(int QuizID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM QuizDescription WHERE QuizID = @QuizID", conn);
                cmd.Parameters.AddWithValue("@QuizID", QuizID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateQuizS GetQuizSRowById(int QuizID)
        {
            CreateQuizS quizS = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT QuizID,QuizTitle,QuizDescription,SubjectId FROM QuizDescription WHERE QuizID = @QuizID", conn);
                cmd.Parameters.AddWithValue("@QuizID", QuizID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    quizS = new CreateQuizS
                    {
                        QuizID = (int)reader["QuizID"],
                        QuizTitle = reader["QuizTitle"].ToString(),
                        QuizDescription = reader["QuizDescription"].ToString(),
                    };
                }
            }
            return quizS;
        }




        public void UpdateQuizS(CreateQuizS quiz)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE QuizDescription SET QuizTitle = @QuizTitle,QuizDescription = @QuizDescription WHERE QuizID = @QuizID", conn);
                cmd.Parameters.AddWithValue("@QuizID", quiz.QuizID);
                cmd.Parameters.AddWithValue("@QuizTitle", quiz.QuizTitle);
                cmd.Parameters.AddWithValue("@QuizDescription", quiz.QuizDescription);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
