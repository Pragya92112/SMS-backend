using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class CourseTopicsDBH
    {
        private readonly string _connectionString;

        public CourseTopicsDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateCourseTopics> GetCourseTopicsByID(int SubjectId)
        {
            var courseTopics = new List<CreateCourseTopics>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT TopicsID, SerialNumber,TopicName,SubjectId FROM CourseTopics WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", SubjectId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    courseTopics.Add(new CreateCourseTopics
                    {
                        TopicsID = (int)reader["TopicsID"],
                        SerialNumber = reader["SerialNumber"].ToString(),
                        TopicName = reader["TopicName"].ToString(),
                        SubjectId = (int)reader["SubjectId"]
                    });
                }
            }
            return courseTopics;
        }



        public void AddCourseTopics(CreateCourseTopics courseTopics)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO CourseTopics (SerialNumber,TopicName, SubjectId) VALUES (@SerialNumber,@TopicName, @SubjectId)", conn);
                cmd.Parameters.AddWithValue("@SerialNumber", courseTopics.SerialNumber);
                cmd.Parameters.AddWithValue("@TopicName", courseTopics.TopicName);
                cmd.Parameters.AddWithValue("@SubjectId", courseTopics.SubjectId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

