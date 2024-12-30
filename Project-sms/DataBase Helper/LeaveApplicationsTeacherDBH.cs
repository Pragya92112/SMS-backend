using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class LeaveApplicationsTeacherDBH
    {
        private readonly string _connectionString;

        public LeaveApplicationsTeacherDBH(string connectionString)
        {
            _connectionString = connectionString;
        }


        public List<CreateLeaveApplicationsTeacher> GetLeaveApplicationsTeacherByTeacherId(int TeacherId)
        {
            var leaveApplicationsTeachers = new List<CreateLeaveApplicationsTeacher>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT LeaveID, LeaveType, FromDate, ToDate,LeaveDays, LeaveDiscriptions,TeacherId FROM LeaveApplicationsTeacher WHERE TeacherId = @TeacherId", conn);
                cmd.Parameters.AddWithValue("@TeacherId", TeacherId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    leaveApplicationsTeachers.Add(new CreateLeaveApplicationsTeacher
                    {
                        LeaveID = (int)reader["LeaveID"],
                        LeaveType = reader.GetString(reader.GetOrdinal("LeaveType")),
                        FromDate = reader.GetDateTime(reader.GetOrdinal("FromDate")),
                        ToDate = reader.GetDateTime(reader.GetOrdinal("ToDate")),
                        LeaveDays = reader.GetOrdinal("LeaveDays"),
                        LeaveDiscriptions = reader.GetString(reader.GetOrdinal("LeaveDiscriptions")),
                        TeacherId = (int)reader["TeacherId"]


                    });
                }
            }
            return leaveApplicationsTeachers;
        }



        public void AddLeaveApplicationsTeacher(CreateLeaveApplicationsTeacher createLeaveApplications)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO LeaveApplicationsTeacher " +
                    "(LeaveType, FromDate, ToDate, LeaveDays,LeaveDiscriptions,TeacherId) VALUES " +
                    "(@LeaveType, @FromDate,@ToDate,@LeaveDays,@LeaveDiscriptions,@TeacherId)", conn);

                cmd.Parameters.AddWithValue("@LeaveType", createLeaveApplications.LeaveType);
                cmd.Parameters.AddWithValue("@FromDate", createLeaveApplications.FromDate);
                cmd.Parameters.AddWithValue("@ToDate", createLeaveApplications.ToDate);
                cmd.Parameters.AddWithValue("@LeaveDays", createLeaveApplications.LeaveDays);
                cmd.Parameters.AddWithValue("@LeaveDiscriptions", createLeaveApplications.LeaveDiscriptions);
                cmd.Parameters.AddWithValue("@TeacherId", createLeaveApplications.TeacherId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void DeleteLeaveApplicationsTeacherById(int LeaveID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM LeaveApplicationsTeacher WHERE LeaveID = @LeaveID", conn);
                cmd.Parameters.AddWithValue("@LeaveID", LeaveID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateLeaveApplicationsTeacher GetLeaveApplicationsTeacherRowById(int LeaveID)
        {
            CreateLeaveApplicationsTeacher  applicationsTeacher = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT LeaveID,LeaveType, FromDate, ToDate, LeaveDays, LeaveDiscriptions,TeacherId FROM LeaveApplicationsTeacher WHERE LeaveID = @LeaveID", conn);
                cmd.Parameters.AddWithValue("@LeaveID", LeaveID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    applicationsTeacher = new CreateLeaveApplicationsTeacher
                    {
                        LeaveID = (int)reader["LeaveID"],
                        LeaveType = reader.GetString(reader.GetOrdinal("LeaveType")),
                        FromDate = reader.GetDateTime(reader.GetOrdinal("FromDate")),
                        ToDate = reader.GetDateTime(reader.GetOrdinal("ToDate")),
                        LeaveDays = reader.GetOrdinal("LeaveDays"),
                        LeaveDiscriptions = reader.GetString(reader.GetOrdinal("LeaveDiscriptions")),
                        TeacherId = (int)reader["TeacherId"]

                    };
                }
            }
            return applicationsTeacher;
        }



        public void UpdateLeaveApplicationsTeacher(CreateLeaveApplicationsTeacher createLeaveApplications)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE LeaveApplicationsTeacher SET" +
                    " LeaveType = @LeaveType, FromDate = @FromDate, ToDate = @ToDate, LeaveDays = @LeaveDays,LeaveDiscriptions = @LeaveDiscriptions WHERE LeaveID = @LeaveID", conn);
                cmd.Parameters.AddWithValue("@LeaveID", createLeaveApplications.LeaveID);
                cmd.Parameters.AddWithValue("@LeaveType", createLeaveApplications.LeaveType);
                cmd.Parameters.AddWithValue("@FromDate", createLeaveApplications.FromDate);
                cmd.Parameters.AddWithValue("@ToDate", createLeaveApplications.ToDate);
                cmd.Parameters.AddWithValue("@LeaveDays", createLeaveApplications.LeaveDays);
                cmd.Parameters.AddWithValue("@LeaveDiscriptions", createLeaveApplications.LeaveDiscriptions);


                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }






    }
}
