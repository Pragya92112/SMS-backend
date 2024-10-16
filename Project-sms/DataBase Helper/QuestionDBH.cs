using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class QuestionDBH
    {
        private readonly string _connectionString;

        public QuestionDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateQuestion> GetQuestionByID(int QuizID)
        {
            var question = new List<CreateQuestion>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
            SqlCommand cmd = new SqlCommand("SELECT QuestionID, QuestionText,QuizID FROM Question WHERE QuizID = @QuizID", conn);
                cmd.Parameters.AddWithValue("@QuizID", QuizID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    question.Add(new CreateQuestion
                    {
                        QuestionID = (int)reader["QuestionID"],
                        QuestionText = reader["QuestionText"].ToString(),
                        QuizID = (int)reader["QuizID"]
                    });
                }
            }
            return question;
        }


        // Method to add a new state
        public void AddQuestion(CreateQuestion question)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Question (QuestionText, QuizID) VALUES (@QuestionText, @QuizID)", conn);
                cmd.Parameters.AddWithValue("@QuestionText", question.QuestionText);
                cmd.Parameters.AddWithValue("@QuizID", question.QuizID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

