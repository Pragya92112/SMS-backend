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

        public void AddQuestionsWithOptions(int quizId, List<QuestionWithOptions> questions)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var question in questions)
                        {
                            
                            var questionQuery = @"
                            INSERT INTO QuestionOption (QuestionText, QuizID)
                            OUTPUT INSERTED.QuestionID
                            VALUES (@QuestionText, @QuizID)";

                            int questionId;
                            using (var command = new SqlCommand(questionQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@QuestionText", question.QuestionText);
                                command.Parameters.AddWithValue("@QuizID", quizId);
                                questionId = (int)command.ExecuteScalar();
                            }

                            
                            foreach (var option in question.Options)
                            {
                                var optionQuery = @"
                                INSERT INTO QuestionOptions (QuestionID, OptionText, IsCorrect)
                                VALUES (@QuestionID, @OptionText, @IsCorrect)";

                                using (var command = new SqlCommand(optionQuery, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@QuestionID", questionId);
                                    command.Parameters.AddWithValue("@OptionText", option.OptionText);
                                    command.Parameters.AddWithValue("@IsCorrect", option.IsCorrect);
                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }






        public List<QuestionWithOptions> GetQuestionsByQuizId(int quizId)
        {
            var questions = new List<QuestionWithOptions>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT q.QuestionID, q.QuestionText, o.OptionID, o.OptionText, o.IsCorrect
            FROM QuestionOption q
            LEFT JOIN QuestionOptions o ON q.QuestionID = o.QuestionID
            WHERE q.QuizID = @QuizID
            ORDER BY q.QuestionID";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuizID", quizId);
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        QuestionWithOptions currentQuestion = null;

                        while (reader.Read())
                        {
                            var questionId = reader.GetInt32(0);

                           
                            if (currentQuestion == null || currentQuestion.QuestionId != questionId)
                            {
                                currentQuestion = new QuestionWithOptions
                                {
                                    QuestionId = questionId,
                                    QuestionText = reader.GetString(1),
                                    Options = new List<Option>()
                                };
                                questions.Add(currentQuestion);
                            }

                            
                            if (!reader.IsDBNull(2)) 
                            {
                                currentQuestion.Options.Add(new Option
                                {
                                    OptionId = reader.GetInt32(2),
                                    OptionText = reader.GetString(3),
                                    IsCorrect = reader.GetBoolean(4)
                                });
                            }
                        }
                    }
                }
            }

            return questions;
        }

    }
}
