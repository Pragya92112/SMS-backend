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

        public bool AddMultipleTopics(List<CreateCourseTopics> topics, out string errorMessage)
        {
            errorMessage = string.Empty;
            string query = @"INSERT INTO CourseTopics (TopicName, SubjectId) VALUES (@TopicName, @SubjectId)";

            // Create a new SQL connection object using the connection string.
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                // Create a SQL command object with the query and the connection.
                SqlCommand command = new SqlCommand(query, connection);
                SqlTransaction transaction = null;

                try
                {
                    // Open the SQL connection.
                    connection.Open();

                    // Start a new SQL transaction.
                    transaction = connection.BeginTransaction();
                    command.Transaction = transaction;

                    // Loop through each topic in the list.
                    foreach (var topic in topics)
                    {
                        // Clear existing parameters for each new insert.
                        command.Parameters.Clear();

                        // Add the TopicName and SubjectId as parameters to the command.
                        command.Parameters.AddWithValue("@TopicName", topic.TopicName);
                        command.Parameters.AddWithValue("@SubjectId", topic.SubjectId);

                        // Execute the query to insert the topic into the database.
                        command.ExecuteNonQuery();
                    }

                    // If all inserts are successful, commit the transaction.
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    // If an error occurs, roll back the transaction.
                    transaction?.Rollback();

                    // Set the error message.
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }




        public async Task<List<Dictionary<string, object>>> GetDataAsync(string query)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        var result = new List<Dictionary<string, object>>();
                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }
                            result.Add(row);
                        }
                        return result;
                    }
                }
            }
        }




        public List<CreateCourseTopics> GetCourseTopicsByID(int TopicsID)
        {
            var topics = new List<CreateCourseTopics>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT Id ,TopicName,SubjectId FROM CourseTopics WHERE Id  = @Id ", conn);
                cmd.Parameters.AddWithValue("@Id ", TopicsID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    topics.Add(new CreateCourseTopics
                    {
                        TopicsID = reader.GetInt32(0),
                        TopicName = reader["TopicName"].ToString(),
                        SubjectId = (int)reader["SubjectId"]
                    });
                }
            }
            return topics;
        }




        public void UpdateCourseTopicsByID(CreateCourseTopics courseTopics)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE CourseTopics SET TopicName = @TopicName WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", courseTopics.TopicsID);
                cmd.Parameters.AddWithValue("@TopicName", courseTopics.TopicName);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}