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


        public List<CreateStudentTimeTableDetails> GetTimeTableDetailsBySectionId(int SectionId)
        {
            var timetabledetails = new List<CreateStudentTimeTableDetails>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT TimetableDetailsId, Day, Time, TeacherName,Subject, SectionId FROM StudentTimetableDetails WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    timetabledetails.Add(new CreateStudentTimeTableDetails
                    {
                        TimetableDetailsId = (int)reader["TimetableDetailsId"],
                        Day = reader["Day"].ToString(),
                        Time = reader["Time"].ToString(),
                        TeacherName = reader["TeacherName"].ToString(),
                        Subject = reader["Subject"].ToString(),
                        SectionId = (int)reader["SectionId"]

                    });
                }
            }
            return timetabledetails;
        }


        // Method to add a new Time table details
        public void AddTimeTableDetails(CreateStudentTimeTableDetails createStudentTimeTable)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO StudentTimetableDetails " +
                    "(Day, Time, TeacherName, Subject,SectionId) VALUES " +
                    "(@Day, @Time,@TeacherName,@Subject,@SectionId)", conn);

                cmd.Parameters.AddWithValue("@Day", createStudentTimeTable.Day);
                cmd.Parameters.AddWithValue("@Time", createStudentTimeTable.Time);
                cmd.Parameters.AddWithValue("@TeacherName", createStudentTimeTable.TeacherName);
                cmd.Parameters.AddWithValue("@Subject", createStudentTimeTable.Subject);
                cmd.Parameters.AddWithValue("@SectionId", createStudentTimeTable.SectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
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
                SqlCommand cmd = new SqlCommand("SELECT TimetableDetailsId,Day, Time, TeacherName, Subject, SectionId FROM StudentTimetableDetails WHERE TimetableDetailsId = @TimetableDetailsId", conn);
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
                        TeacherName = reader["TeacherName"].ToString(),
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
                    " Day = @Day, Time = @Time, TeacherName = @TeacherName, Subject = @Subject WHERE TimetableDetailsId = @TimetableDetailsId", conn);
                cmd.Parameters.AddWithValue("@TimetableDetailsId", createStudentTimeTableDetails.TimetableDetailsId);
                cmd.Parameters.AddWithValue("@Day", createStudentTimeTableDetails.Day);
                cmd.Parameters.AddWithValue("@Time", createStudentTimeTableDetails.Time);
                cmd.Parameters.AddWithValue("@TeacherName", createStudentTimeTableDetails.TeacherName);
                cmd.Parameters.AddWithValue("@Subject", createStudentTimeTableDetails.Subject);
          

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
