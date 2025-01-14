using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class StudentTimeTableDetailsDBH
    {
        private readonly string _connectionString;

        public StudentTimeTableDetailsDBH(string connectionString)
        {
            _connectionString = connectionString;
        }


        public List<Dictionary<string, object>> GetTimeTableDetailsBySectionId(int SectionId)
        {
            var timetabledetails = new List<Dictionary<string, object>>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT 
                std.TimetableDetailsId, 
                std.Day, 
                std.Time, 
                std.TeacherId, 
                at.Name AS TeacherName, 
                std.Subject, 
                std.SectionId
            FROM 
                StudentTimetableDetails std
            JOIN 
                AddTeachers at 
            ON 
                std.TeacherId = at.EnrollmentNumber
            WHERE 
                std.SectionId = @SectionId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var row = new Dictionary<string, object>
            {
                { "TimetableDetailsId", reader["TimetableDetailsId"] },
                { "Day", reader["Day"].ToString() },
                { "Time", reader["Time"].ToString() },
                { "TeacherId", reader["TeacherId"] },
                { "TeacherName", reader["TeacherName"].ToString() },
                { "Subject", reader["Subject"].ToString() },
                { "SectionId", reader["SectionId"] }
            };

                    timetabledetails.Add(row);
                }
            }

            return timetabledetails;
        }


        public void AddTimeTableDetails(List<CreateStudentTimeTableDetails> timeTableDetailsList, int sectionId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                foreach (var timeTableDetails in timeTableDetailsList)
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO StudentTimetableDetails " +
                        "(Day, Time, TeacherId, Subject, SectionId) VALUES " +
                        "(@Day, @Time, @TeacherId, @Subject, @SectionId)", conn);

                    cmd.Parameters.AddWithValue("@Day", timeTableDetails.Day);
                    cmd.Parameters.AddWithValue("@Time", timeTableDetails.Time);
                    cmd.Parameters.AddWithValue("@TeacherId", timeTableDetails.TeacherId);
                    cmd.Parameters.AddWithValue("@Subject", timeTableDetails.Subject);
                    cmd.Parameters.AddWithValue("@SectionId", sectionId);

                    cmd.ExecuteNonQuery();
                }
            }
        }


        public void DeleteTimeTableDetailsById(int TimetbaleId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM StudentTimetableDetails WHERE TimetableDetailsId = @TimetableDetailsId", conn);
                cmd.Parameters.AddWithValue("@TimetableDetailsId", TimetbaleId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateStudentTimeTableDetails GetTimeTableDetailsRowById(int TimetableDetailsId)
        {
            CreateStudentTimeTableDetails timeTableDetails = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT TimetableDetailsId,Day, Time, TeacherId, Subject, SectionId FROM StudentTimetableDetails WHERE TimetableDetailsId = @TimetableDetailsId", conn);
                cmd.Parameters.AddWithValue("@TimetableDetailsId", TimetableDetailsId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    timeTableDetails = new CreateStudentTimeTableDetails
                    {
                        TimetableDetailsId = (int)reader["TimetableDetailsId"],
                        Day = reader["Day"].ToString(),
                        Time = reader["Time"].ToString(),
                        TeacherId = (int)reader["TeacherId"],
                        Subject = reader["Subject"].ToString(),
                        SectionId = (int)reader["SectionId"]
                    };
                }
            }
            return timeTableDetails;
        }




        public void UpdateTimeTableDetails(CreateStudentTimeTableDetails createStudentTimeTableDetails)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE StudentTimetableDetails SET" +
                    " Day = @Day, Time = @Time, TeacherId = @TeacherId, Subject = @Subject WHERE TimetableDetailsId = @TimetableDetailsId", conn);
                cmd.Parameters.AddWithValue("@TimetableDetailsId", createStudentTimeTableDetails.TimetableDetailsId);
                cmd.Parameters.AddWithValue("@Day", createStudentTimeTableDetails.Day);
                cmd.Parameters.AddWithValue("@Time", createStudentTimeTableDetails.Time);
                cmd.Parameters.AddWithValue("@TeacherId", createStudentTimeTableDetails.TeacherId);
                cmd.Parameters.AddWithValue("@Subject", createStudentTimeTableDetails.Subject);
          

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
