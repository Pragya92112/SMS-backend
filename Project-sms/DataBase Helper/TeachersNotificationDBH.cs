using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class TeachersNotificationDBH
    {
        private readonly string _connectionString;

        public TeachersNotificationDBH(string connectionString)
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



        public void AddTeachersNotification(TeachersNotification teachers)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO TeacherNotification (NotificationTopic, NotificationText) VALUES (@NotificationText, @NotificationText)", conn);
                cmd.Parameters.AddWithValue("@NotificationTopic", teachers.NotificationTopic);
                cmd.Parameters.AddWithValue("@NotificationText", teachers.NotificationText);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void DeleteTeachersNotificationById(int NotificationID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM TeacherNotification WHERE NotificationID = @NotificationID", conn);
                cmd.Parameters.AddWithValue("@NotificationID", NotificationID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public TeachersNotification GetTeachersNotificationRowById(int NotificationID)
        {
            TeachersNotification teachers = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT NotificationID,NotificationTopic,NotificationText FROM TeacherNotification WHERE NotificationID = @NotificationID", conn);
                cmd.Parameters.AddWithValue("@NotificationID", NotificationID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    teachers = new TeachersNotification
                    {
                        NotificationID = (int)reader["NotificationID"],
                        NotificationTopic = reader["NotificationTopic"].ToString(),
                        NotificationText = reader["NotificationText"].ToString(),
                    };
                }
            }
            return teachers;
        }




        public void UpdateTeachersNotification(TeachersNotification teachers)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE TeacherNotification SET NotificationTopic = @NotificationTopic,NotificationText = @NotificationText WHERE NotificationID = @NotificationID", conn);
                cmd.Parameters.AddWithValue("@NotificationID", teachers.NotificationID);
                cmd.Parameters.AddWithValue("@NotificationTopic", teachers.NotificationTopic);
                cmd.Parameters.AddWithValue("@NotificationText", teachers.NotificationText);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
