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


        public void DeleteQuestionById(int QuestionID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Question WHERE QuestionID = @QuestionID", conn);
                cmd.Parameters.AddWithValue("@QuestionID", QuestionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateQuestion GetQuestionRowById(int QuestionID)
        {
            CreateQuestion question = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT QuestionID,QuestionText,QuizID FROM Question WHERE QuestionID = @QuestionID", conn);
                cmd.Parameters.AddWithValue("@QuestionID", QuestionID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    question = new CreateQuestion
                    {
                        QuestionID = (int)reader["QuestionID"],
                        QuestionText = reader["QuestionText"].ToString(),
                        QuizID = (int)reader["QuizID"]
                    };
                }
            }
            return question;
        }




        public void UpdateQuestion(CreateQuestion question)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Question SET QuestionText = @QuestionText WHERE QuestionID = @QuestionID", conn);
                cmd.Parameters.AddWithValue("@QuestionID", question.QuestionID);
                cmd.Parameters.AddWithValue("@QuestionText", question.QuestionText);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }




    }
}

