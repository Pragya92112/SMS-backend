using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class QuizDBHelper
    {
        private readonly string _connectionString;

        public QuizDBHelper(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool HasAlreadySubmitted(int enrollmentNumber, int quizID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"
                SELECT COUNT(*) 
                FROM StudentQuizSubmissions 
                WHERE EnrollmentNumber = @EnrollmentNumber 
                AND QuizID = @QuizID";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);
                    command.Parameters.AddWithValue("@QuizID", quizID);

                    connection.Open();
                    int count = (int)command.ExecuteScalar();

                    // Return true if count is greater than 0, meaning the student has already submitted the quiz
                    return count > 0;
                }
            }
        }

        public int SubmitQuiz(StudentQuizSubmission submission)
        {
            int submissionId;

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Insert Quiz Submission
                        var submissionQuery = @"
                        INSERT INTO StudentQuizSubmissions (EnrollmentNumber, QuizID, SubmissionDate, TotalMarks)
                        OUTPUT INSERTED.SubmissionID
                        VALUES (@EnrollmentNumber, @QuizID, GETDATE(), 0)";

                        using (var cmd = new SqlCommand(submissionQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@EnrollmentNumber", submission.EnrollmentNumber);
                            cmd.Parameters.AddWithValue("@QuizID", submission.QuizID);

                            submissionId = (int)cmd.ExecuteScalar();
                        }

                        int totalMarks = 0;

                        // Insert Answers
                        foreach (var answer in submission.Answers)
                        {
                            var isCorrect = CheckIfAnswerIsCorrect(answer.QuestionID, answer.SelectedOptionID, connection, transaction);

                            if (isCorrect)
                            {
                                totalMarks++;
                            }

                            var answerQuery = @"
                            INSERT INTO StudentQuizAnswers (SubmissionID, QuestionID, SelectedOptionID, IsCorrect)
                            VALUES (@SubmissionID, @QuestionID, @SelectedOptionID, @IsCorrect)";

                            using (var cmd = new SqlCommand(answerQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@SubmissionID", submissionId);
                                cmd.Parameters.AddWithValue("@QuestionID", answer.QuestionID);
                                cmd.Parameters.AddWithValue("@SelectedOptionID", answer.SelectedOptionID);
                                cmd.Parameters.AddWithValue("@IsCorrect", isCorrect);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Update Total Marks
                        var updateMarksQuery = @"
                        UPDATE StudentQuizSubmissions 
                        SET TotalMarks = @TotalMarks 
                        WHERE SubmissionID = @SubmissionID";

                        using (var cmd = new SqlCommand(updateMarksQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@TotalMarks", totalMarks);
                            cmd.Parameters.AddWithValue("@SubmissionID", submissionId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Error submitting quiz: " + ex.Message);
                    }
                }
            }

            return submissionId;
        }

        private bool CheckIfAnswerIsCorrect(int questionId, int selectedOptionId, SqlConnection connection, SqlTransaction transaction)
        {
            var query = @"
            SELECT IsCorrect FROM QuestionOptions
            WHERE QuestionID = @QuestionID AND OptionID = @SelectedOptionID";

            using (var cmd = new SqlCommand(query, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@QuestionID", questionId);
                cmd.Parameters.AddWithValue("@SelectedOptionID", selectedOptionId);

                return (bool)cmd.ExecuteScalar();
            }
        }


    }
}
