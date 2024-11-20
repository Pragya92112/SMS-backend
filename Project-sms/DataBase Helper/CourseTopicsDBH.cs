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
                SqlCommand cmd = new SqlCommand("SELECT TopicsID,TopicName,SubjectId FROM CourseTopics WHERE SubjectId = @SubjectId", conn);
                cmd.Parameters.AddWithValue("@SubjectId", SubjectId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    courseTopics.Add(new CreateCourseTopics
                    {
                        TopicsID = (int)reader["TopicsID"],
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
                
                SqlCommand cmd = new SqlCommand("INSERT INTO CourseTopics (TopicName, SubjectId) VALUES (@TopicName, @SubjectId)", conn);
                   
                cmd.Parameters.AddWithValue("@TopicName", courseTopics.TopicName);
                cmd.Parameters.AddWithValue("@SubjectId", courseTopics.SubjectId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteCourseTopicsById(int TopicsID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM CourseTopics WHERE TopicsID = @TopicsID", conn);
                cmd.Parameters.AddWithValue("@TopicsID", TopicsID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateCourseTopics GetCourseTopicsRowById(int TopicsID)
        {
            CreateCourseTopics courseTopics = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT TopicsID,TopicName,SubjectId FROM CourseTopics WHERE TopicsID = @TopicsID", conn);
                cmd.Parameters.AddWithValue("@TopicsID", TopicsID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    courseTopics = new CreateCourseTopics
                    {
                        TopicsID = (int)reader["TopicsID"],
                        TopicName = reader["TopicName"].ToString(),
                        SubjectId = (int)reader["SubjectId"]
                    };
                }
            }
            return courseTopics;
        }




        public void UpdateCourseTopics(CreateCourseTopics courseTopics)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE CourseTopics SET TopicName = @TopicName WHERE TopicsID = @TopicsID", conn);
                cmd.Parameters.AddWithValue("@TopicsID", courseTopics.TopicsID);
                cmd.Parameters.AddWithValue("@TopicName", courseTopics.TopicName);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

