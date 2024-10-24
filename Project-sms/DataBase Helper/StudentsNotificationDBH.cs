using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class StudentsNotificationDBH
    {
        private readonly string _connectionString;

        public StudentsNotificationDBH(string connectionString)
        {
            _connectionString = connectionString;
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



        public void AddStudentsNotification(StudentsNotification students)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO StudentNotification (NotificationTopic, NotificationText) VALUES (@NotificationTopic, @NotificationText)", conn);
                cmd.Parameters.AddWithValue("@NotificationTopic", students.NotificationTopic);
                cmd.Parameters.AddWithValue("@NotificationText", students.NotificationText);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void DeleteStudentsNotificationById(int NotificationID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM StudentNotification WHERE NotificationID = @NotificationID", conn);
                cmd.Parameters.AddWithValue("@NotificationID", NotificationID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public StudentsNotification GetStudentsNotificationRowById(int NotificationID)
        {
            StudentsNotification students = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT NotificationID,NotificationTopic,NotificationText FROM StudentNotification WHERE NotificationID = @NotificationID", conn);
                cmd.Parameters.AddWithValue("@NotificationID", NotificationID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    students = new StudentsNotification
                    {
                        NotificationID = (int)reader["NotificationID"],
                        NotificationTopic = reader["NotificationTopic"].ToString(),
                        NotificationText = reader["NotificationText"].ToString(),
                    };
                }
            }
            return students;
        }




        public void UpdateStudentsNotification(StudentsNotification students)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE StudentNotification SET NotificationTopic = @NotificationTopic,NotificationText = @NotificationText WHERE NotificationID = @NotificationID", conn);
                cmd.Parameters.AddWithValue("@NotificationID", students.NotificationID);
                cmd.Parameters.AddWithValue("@NotificationTopic", students.NotificationTopic);
                cmd.Parameters.AddWithValue("@NotificationText", students.NotificationText);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


    }
}
