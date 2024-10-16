using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class TimeTableDBH
    {
        private readonly string _connectionString;

        public TimeTableDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        
        public List<TimeTable> GetTimeTableById(int SectionId)
        {
            var timetable = new List<TimeTable>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT TimetbaleId, TimeSlot, Sunday, Monday,Tuesday,Wednesday,Thursday,Friday,Saturday, SectionId FROM StudentTimetable WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    timetable.Add(new TimeTable
                    {
                        TimetbaleId = (int)reader["TimetbaleId"],
                        TimeSlot = reader["TimeSlot"].ToString(),
                        Sunday = reader["Sunday"].ToString(),
                        Monday = reader["Monday"].ToString(),
                        Tuesday = reader["Tuesday"].ToString(),
                        Wednesday = reader["Wednesday"].ToString(),
                        Thursday = reader["Thursday"].ToString(),
                        Friday = reader["Friday"].ToString(),
                        Saturday = reader["Saturday"].ToString(),
                        SectionId = (int)reader["SectionId"]

                    });
                }
            }
            return timetable;
        }


        // Method to add a new state
        public void AddTimeTable(TimeTable timeTable)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO StudentTimetable (TimeSlot, Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday,SectionId) VALUES (@TimeSlot, @Sunday,@Monday,@Tuesday,@Wednesday,@Thursday,@Friday,@Saturday,@SectionId)", conn);
                cmd.Parameters.AddWithValue("@TimeSlot", timeTable.TimeSlot);
                cmd.Parameters.AddWithValue("@Sunday", timeTable.Sunday);
                cmd.Parameters.AddWithValue("@Monday", timeTable.Monday);
                cmd.Parameters.AddWithValue("@Tuesday", timeTable.Tuesday);
                cmd.Parameters.AddWithValue("@Wednesday", timeTable.Wednesday);
                cmd.Parameters.AddWithValue("@Thursday", timeTable.Thursday);
                cmd.Parameters.AddWithValue("@Friday", timeTable.Friday);
                cmd.Parameters.AddWithValue("@Saturday", timeTable.Saturday);
                cmd.Parameters.AddWithValue("@SectionId", timeTable.SectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        
        public void DeleteTimeTableById(int TimetbaleId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM StudentTimetable WHERE TimetbaleId = @TimetbaleId", conn);
                cmd.Parameters.AddWithValue("@TimetbaleId", TimetbaleId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public TimeTable GetTimeTableRowById(int TimetbaleId)
        {
            TimeTable timeTable = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT TimetbaleId, TimeSlot, Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, SectionId FROM StudentTimetable WHERE TimetbaleId = @TimetbaleId", conn);
                cmd.Parameters.AddWithValue("@TimetbaleId", TimetbaleId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    timeTable = new TimeTable
                    {
                        TimetbaleId = (int)reader["TimetbaleId"],
                        TimeSlot = reader["TimeSlot"].ToString(),
                        Sunday = reader["Sunday"].ToString(),
                        Monday = reader["Monday"].ToString(),
                        Tuesday = reader["Tuesday"].ToString(),
                        Wednesday = reader["Wednesday"].ToString(),
                        Thursday = reader["Thursday"].ToString(),
                        Friday = reader["Friday"].ToString(),
                        Saturday = reader["Saturday"].ToString(),
                        SectionId = (int)reader["SectionId"]
                    };
                }
            }
            return timeTable;
        }




        public void UpdateTimeTable(TimeTable timeTable)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE StudentTimetable SET TimeSlot = @TimeSlot, Sunday = @Sunday, Monday = @Monday, Tuesday = @Tuesday, Wednesday = @Wednesday, Thursday = @Thursday, Friday = @Friday, Saturday = @Saturday, SectionId = @SectionId WHERE TimetbaleId = @TimetbaleId", conn);
                cmd.Parameters.AddWithValue("@TimetbaleId", timeTable.TimetbaleId);
                cmd.Parameters.AddWithValue("@TimeSlot", timeTable.TimeSlot);
                cmd.Parameters.AddWithValue("@Sunday", timeTable.Sunday);
                cmd.Parameters.AddWithValue("@Monday", timeTable.Monday);
                cmd.Parameters.AddWithValue("@Tuesday", timeTable.Tuesday);
                cmd.Parameters.AddWithValue("@Wednesday", timeTable.Wednesday);
                cmd.Parameters.AddWithValue("@Thursday", timeTable.Thursday);
                cmd.Parameters.AddWithValue("@Friday", timeTable.Friday);
                cmd.Parameters.AddWithValue("@Saturday", timeTable.Saturday);
                cmd.Parameters.AddWithValue("@SectionId", timeTable.SectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}

