using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class QuestionOptionDBH
    {
        private readonly string _connectionString;

        public QuestionOptionDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateQuestionOption> GetQuestionOptionByID(int QuestionID)
        {
            var questionoption = new List<CreateQuestionOption>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT OptionID, OptionText,IsCorrect,QuestionID FROM QuestionOption WHERE QuestionID = @QuestionID", conn);
                cmd.Parameters.AddWithValue("@QuestionID", QuestionID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    questionoption.Add(new CreateQuestionOption
                    {
                        OptionID = (int)reader["OptionID"],
                        OptionText = reader["OptionText"].ToString(),
                        IsCorrect = reader["IsCorrect"].ToString(),
                        QuestionID = (int)reader["QuestionID"]
                    });
                }
            }
            return questionoption;
        }



        public void AddQuestionOption(CreateQuestionOption questionoption)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO QuestionOption (OptionText,IsCorrect, QuestionID) VALUES (@OptionText,@IsCorrect, @QuestionID)", conn);
                cmd.Parameters.AddWithValue("@OptionText", questionoption.OptionText);
                cmd.Parameters.AddWithValue("@IsCorrect", questionoption.IsCorrect);
                cmd.Parameters.AddWithValue("@QuestionID", questionoption.QuestionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void DeleteQuestionOptionById(int OptionID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM QuestionOption WHERE OptionID = @OptionID", conn);
                cmd.Parameters.AddWithValue("@OptionID", OptionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateQuestionOption GetQuestionOptionRowById(int OptionID)
        {
            CreateQuestionOption questionOption = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT OptionID,OptionText,IsCorrect,QuestionID FROM QuestionOption WHERE OptionID = @OptionID", conn);
                cmd.Parameters.AddWithValue("@OptionID", OptionID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    questionOption = new CreateQuestionOption
                    {
                        OptionID = (int)reader["OptionID"],
                        OptionText = reader["OptionText"].ToString(),
                        IsCorrect = reader["IsCorrect"].ToString(),
                    };
                }
            }
            return questionOption;
        }




        public void UpdateQuestionOption(CreateQuestionOption questionoption)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE QuestionOption SET OptionText = @OptionText,IsCorrect =@IsCorrect WHERE OptionID = @OptionID", conn);
                cmd.Parameters.AddWithValue("@OptionID", questionoption.OptionID);
                cmd.Parameters.AddWithValue("@IsCorrect", questionoption.IsCorrect);
                cmd.Parameters.AddWithValue("@OptionText", questionoption.OptionText);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }







    }
}

