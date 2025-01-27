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

        public void DeleteQuizSubjectById(int SubjectId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM QuizSubject WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", SubjectId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateQuiz GetQuizRowById(int SubjectId)
        {
            CreateQuiz quiz = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SubjectId,SubjectName,SubjectCode,SectionId FROM QuizSubject WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", SubjectId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    quiz = new CreateQuiz
                    {
                        SubjectId = (int)reader["SubjectId"],
                        SubjectName = reader["SubjectName"].ToString(),
                        SubjectCode = reader["SubjectCode"].ToString()
                    };
                }
            }
            return quiz;
        }




        public void UpdateQuiz(CreateQuiz quiz)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE QuizSubject SET SubjectName = @SubjectName,SubjectCode = @SubjectCode WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", quiz.SubjectId);
                cmd.Parameters.AddWithValue("@SubjectName", quiz.SubjectName);
                cmd.Parameters.AddWithValue("@SubjectCode", quiz.SubjectCode);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public List<QuizDescriptions> GetQuizzesBySubjectId(int subjectId)
        {
            var quizzes = new List<QuizDescriptions>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT QuizID, QuizTitle, QuizDescription, CreatedDate, SubjectId
            FROM QuizDescription
            WHERE SubjectId = @SubjectId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SubjectId", subjectId);
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            quizzes.Add(new QuizDescriptions
                            {
                                QuizId = reader.GetInt32(0),
                                QuizTitle = reader.GetString(1),
                                QuizDescription = reader.GetString(2),
                                CreatedDate = reader.GetDateTime(3),
                                SubjectId = reader.GetInt32(4)
                            });
                        }
                    }
                }
            }

            return quizzes;
        }




        public QuizDetailsDto GetQuizDetailsWithQuestions(int quizId)
        {
            var quizDetails = new QuizDetailsDto();
            using (var connection = new SqlConnection(_connectionString))
            {
                // Query to get quiz details
                var quizQuery = @"
            SELECT QuizID, QuizTitle, QuizDescription
            FROM QuizDescription
            WHERE QuizID = @QuizID";

                // Query to get questions
                var questionQuery = @"
            SELECT QuestionID, QuestionText
            FROM QuestionOption
            WHERE QuizID = @QuizID";

                // Query to get options for a question
                var optionsQuery = @"
            SELECT OptionID, OptionText, IsCorrect
            FROM QuestionOptions
            WHERE QuestionID = @QuestionID";

                connection.Open();

                // Get Quiz Details
                using (var command = new SqlCommand(quizQuery, connection))
                {
                    command.Parameters.AddWithValue("@QuizID", quizId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            quizDetails.QuizId = reader.GetInt32(0);
                            quizDetails.QuizTitle = reader.GetString(1);
                            quizDetails.QuizDescription = reader.GetString(2);
                        }
                    }
                }

                // Get Questions and Options
                quizDetails.Questions = new List<QuestionDto>();
                using (var questionCommand = new SqlCommand(questionQuery, connection))
                {
                    questionCommand.Parameters.AddWithValue("@QuizID", quizId);
                    using (var questionReader = questionCommand.ExecuteReader())
                    {
                        while (questionReader.Read())
                        {
                            var questionId = questionReader.GetInt32(0);
                            var question = new QuestionDto
                            {
                                QuestionId = questionId,
                                QuestionText = questionReader.GetString(1),
                                Options = new List<OptionDto>()
                            };

                            // Fetch options for the question
                            using (var optionCommand = new SqlCommand(optionsQuery, connection))
                            {
                                optionCommand.Parameters.AddWithValue("@QuestionID", questionId);
                                using (var optionReader = optionCommand.ExecuteReader())
                                {
                                    while (optionReader.Read())
                                    {
                                        question.Options.Add(new OptionDto
                                        {
                                            OptionId = optionReader.GetInt32(0),
                                            OptionText = optionReader.GetString(1),
                                            IsCorrect = optionReader.GetBoolean(2)
                                        });
                                    }
                                }
                            }

                            quizDetails.Questions.Add(question);
                        }
                    }
                }
            }

            return quizDetails;
        }


    }
}

