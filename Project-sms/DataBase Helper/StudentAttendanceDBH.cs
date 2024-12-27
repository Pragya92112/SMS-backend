using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class StudentAttendanceDBH
    {
        private readonly string _connectionString;

        public StudentAttendanceDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Add Attendance for Students
        public bool AddAttendance(List<StudentAttendance> attendanceRecords)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var record in attendanceRecords)
                        {
                            var query = @"
                            INSERT INTO StudentAttendance (EnrollmentNumber, SectionId, AttendanceDate, IsPresent)
                            VALUES (@EnrollmentNumber, @SectionId, @AttendanceDate, @IsPresent)";

                            using (var command = new SqlCommand(query, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@EnrollmentNumber", record.EnrollmentNumber);
                                command.Parameters.AddWithValue("@SectionId", record.SectionId);
                                command.Parameters.AddWithValue("@AttendanceDate", record.AttendanceDate);
                                command.Parameters.AddWithValue("@IsPresent", record.IsPresent);

                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        // Retrieve Attendance by SectionId
        public List<StudentAttendance> GetAttendanceBySection(int sectionId)
        {
            var attendanceList = new List<StudentAttendance>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
                SELECT AttendanceId, EnrollmentNumber, SectionId, AttendanceDate, IsPresent
                FROM StudentAttendance
                WHERE SectionId = @SectionId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectionId", sectionId);
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            attendanceList.Add(new StudentAttendance
                            {
                                AttendanceId = reader.GetInt32(0),
                                EnrollmentNumber = reader.GetInt32(1),
                                SectionId = reader.GetInt32(2),
                                AttendanceDate = reader.GetDateTime(3),
                                IsPresent = reader.GetBoolean(4)
                            });
                        }
                    }
                }
            }

            return attendanceList;
        }
    }
}
