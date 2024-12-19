using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class CourseTopicDBH
    {
        private readonly string _connectionString;

        public CourseTopicDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool AddMultipleTopics(List<CourseTopicModel> topics, out string errorMessage)
        {
            errorMessage = string.Empty;
            string query = @"INSERT INTO CourseTopics (TopicName, SubjectId) VALUES (@TopicName, @SubjectId)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                SqlTransaction transaction = null;

                try
                {
                    connection.Open();
                    transaction = connection.BeginTransaction();
                    command.Transaction = transaction;

                    foreach (var topic in topics)
                    {
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@TopicName", topic.TopicName);
                        command.Parameters.AddWithValue("@SubjectId", topic.SubjectId);
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }

        public List<CourseTopicModel> GetTopicsBySubjectId(int subjectId)
        {
            var topics = new List<CourseTopicModel>();
            string query = "SELECT Id, TopicName, SubjectId FROM CourseTopics WHERE SubjectId = @SubjectId";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@SubjectId", subjectId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            topics.Add(new CourseTopicModel
                            {
                                Id = reader.GetInt32(0),
                                TopicName = reader.GetString(1),
                                SubjectId = reader.GetInt32(2)
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    // Handle exception
                }
            }

            return topics;
        }

        public bool UpdateTopic(CourseTopicModel topic, out string errorMessage)
        {
            errorMessage = string.Empty;
            string query = "UPDATE CourseTopics SET TopicName = @TopicName, SubjectId = @SubjectId WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@Id", topic.Id);
                    command.Parameters.AddWithValue("@TopicName", topic.TopicName);
                    command.Parameters.AddWithValue("@SubjectId", topic.SubjectId);
                    command.ExecuteNonQuery();

                    return true;
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }

        public bool DeleteTopic(int id, out string errorMessage)
        {
            errorMessage = string.Empty;
            string query = "DELETE FROM CourseTopics WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();

                    return true;
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }

    }
}