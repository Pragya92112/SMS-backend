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


        public bool IsAttendanceSubmitted(int sectionId, DateTime attendanceDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT COUNT(1)
            FROM StudentAttendance
            WHERE SectionId = @SectionId AND CAST(AttendanceDate AS DATE) = @AttendanceDate";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectionId", sectionId);
                    command.Parameters.AddWithValue("@AttendanceDate", attendanceDate.Date);

                    connection.Open();
                    return (int)command.ExecuteScalar() > 0;
                }
            }
        }

       
        public List<StudentAttendance> GetAttendanceByDateAndSection(int sectionId, DateTime attendanceDate)
        {
            var attendanceList = new List<StudentAttendance>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT AttendanceId, EnrollmentNumber, SectionId, AttendanceDate, IsPresent
            FROM StudentAttendance
            WHERE SectionId = @SectionId AND CAST(AttendanceDate AS DATE) = @AttendanceDate";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectionId", sectionId);
                    command.Parameters.AddWithValue("@AttendanceDate", attendanceDate.Date);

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




        public bool AddAttendanceByDate(List<StudentAttendance> attendanceRecords, DateTime attendanceDate)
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
                                command.Parameters.AddWithValue("@AttendanceDate", attendanceDate);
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



        public bool UpdateMultipleAttendance(List<StudentAttendance> attendanceRecords)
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
                        UPDATE StudentAttendance
                        SET IsPresent = @IsPresent
                        WHERE AttendanceId = @AttendanceId";

                            using (var command = new SqlCommand(query, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@AttendanceId", record.AttendanceId);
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


        
        public List<StudentAttendance> GetStudentAttendance(int enrollmentNumber)
        {
            var attendanceList = new List<StudentAttendance>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT AttendanceId, EnrollmentNumber, SectionId, AttendanceDate, IsPresent
            FROM StudentAttendance
            WHERE EnrollmentNumber = @EnrollmentNumber
            ORDER BY AttendanceDate DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);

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

        
        public StudentAttendanceSummary GetStudentAttendanceSummary(int enrollmentNumber)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT 
                COUNT(*) AS TotalClasses,
                SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) AS TotalPresents
            FROM StudentAttendance
            WHERE EnrollmentNumber = @EnrollmentNumber";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new StudentAttendanceSummary
                            {
                                TotalClasses = reader.GetInt32(0),
                                TotalPresents = reader.IsDBNull(1) ? 0 : reader.GetInt32(1)
                            };
                        }
                    }
                }
            }

            return null;
        }



        public List<StudentAttendance> GetStudentAttendanceByDateRange(int enrollmentNumber, DateTime fromDate, DateTime toDate)
        {
            var attendanceList = new List<StudentAttendance>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT AttendanceId, EnrollmentNumber, SectionId, AttendanceDate, IsPresent
            FROM StudentAttendance
            WHERE EnrollmentNumber = @EnrollmentNumber
              AND CAST(AttendanceDate AS DATE) BETWEEN @FromDate AND @ToDate
            ORDER BY AttendanceDate";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);
                    command.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    command.Parameters.AddWithValue("@ToDate", toDate.Date);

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




        public List<StudentAttendance> GetAttendanceBySectionAndDate(int sectionId, DateTime date)
        {
            var attendanceList = new List<StudentAttendance>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT AttendanceId, EnrollmentNumber, SectionId, AttendanceDate, IsPresent
            FROM StudentAttendance
            WHERE SectionId = @SectionId AND CAST(AttendanceDate AS DATE) = @Date";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectionId", sectionId);
                    command.Parameters.AddWithValue("@Date", date.Date);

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


        public List<StudentAttendance> GetAttendanceBySectionAndRange(int sectionId, DateTime fromDate, DateTime toDate)
        {
            var attendanceList = new List<StudentAttendance>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT AttendanceId, EnrollmentNumber, SectionId, AttendanceDate, IsPresent
            FROM StudentAttendance
            WHERE SectionId = @SectionId 
              AND CAST(AttendanceDate AS DATE) BETWEEN @FromDate AND @ToDate
            ORDER BY AttendanceDate";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectionId", sectionId);
                    command.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    command.Parameters.AddWithValue("@ToDate", toDate.Date);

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


        public DailyAttendanceSummary GetDailyAttendanceSummary(int sectionId, DateTime date)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT 
                SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) AS TotalPresent,
                SUM(CASE WHEN IsPresent = 0 THEN 1 ELSE 0 END) AS TotalAbsent
            FROM StudentAttendance
            WHERE SectionId = @SectionId AND CAST(AttendanceDate AS DATE) = @Date";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectionId", sectionId);
                    command.Parameters.AddWithValue("@Date", date.Date);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new DailyAttendanceSummary
                            {
                                TotalPresent = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                                TotalAbsent = reader.IsDBNull(1) ? 0 : reader.GetInt32(1)
                            };
                        }
                    }
                }
            }

            return new DailyAttendanceSummary { TotalPresent = 0, TotalAbsent = 0 };
        }


        public List<WeeklyAttendanceSummary> GetWeeklyAttendanceSummary()
        {
            var summaryList = new List<WeeklyAttendanceSummary>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
            SELECT 
                DATENAME(WEEKDAY, AttendanceDate) AS Day,
                SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) AS TotalPresent,
                SUM(CASE WHEN IsPresent = 0 THEN 1 ELSE 0 END) AS TotalAbsent
            FROM StudentAttendance
            GROUP BY DATENAME(WEEKDAY, AttendanceDate), DATEPART(WEEKDAY, AttendanceDate)
            ORDER BY DATEPART(WEEKDAY, AttendanceDate)";

                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            summaryList.Add(new WeeklyAttendanceSummary
                            {
                                Day = reader.GetString(0),
                                TotalPresent = reader.GetInt32(1),
                                TotalAbsent = reader.GetInt32(2)
                            });
                        }
                    }
                }
            }

            return summaryList;
        }





    }
}
