using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class AcademicYearDBH
    {
        private readonly string _connectionString;

        public AcademicYearDBH(string connectionString)
        {
            _connectionString = connectionString;
        }


        public List<AcademicYear> GetAllAcademicYears()
        {
            List<AcademicYear> academicYears = new List<AcademicYear>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM AcademicYear ORDER BY StartDate DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        academicYears.Add(new AcademicYear
                        {
                            AcademicYearID = Convert.ToInt32(reader["AcademicYearID"]),
                            YearName = reader["YearName"].ToString(),
                            StartDate = Convert.ToDateTime(reader["StartDate"]),
                            EndDate = Convert.ToDateTime(reader["EndDate"]),
                            Status = Convert.ToBoolean(reader["Status"])
                        });
                    }
                }
            }
            return academicYears;
        }

        
        public AcademicYear GetAcademicYearById(int id)
        {
            AcademicYear academicYear = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM AcademicYear WHERE AcademicYearID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            academicYear = new AcademicYear
                            {
                                AcademicYearID = Convert.ToInt32(reader["AcademicYearID"]),
                                YearName = reader["YearName"].ToString(),
                                StartDate = Convert.ToDateTime(reader["StartDate"]),
                                EndDate = Convert.ToDateTime(reader["EndDate"]),
                                Status = Convert.ToBoolean(reader["Status"])
                            };
                        }
                    }
                }
            }

            return academicYear;
        }

       
        public bool AddAcademicYear(AcademicYear academicYear)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "INSERT INTO AcademicYear (YearName, StartDate, EndDate, Status) VALUES (@YearName, @StartDate, @EndDate, @Status)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@YearName", academicYear.YearName);
                    cmd.Parameters.AddWithValue("@StartDate", academicYear.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", academicYear.EndDate);
                    cmd.Parameters.AddWithValue("@Status", academicYear.Status);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

       
        public bool UpdateAcademicYear(AcademicYear academicYear)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE AcademicYear SET YearName = @YearName, StartDate = @StartDate, EndDate = @EndDate, Status = @Status WHERE AcademicYearID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", academicYear.AcademicYearID);
                    cmd.Parameters.AddWithValue("@YearName", academicYear.YearName);
                    cmd.Parameters.AddWithValue("@StartDate", academicYear.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", academicYear.EndDate);
                    cmd.Parameters.AddWithValue("@Status", academicYear.Status);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        
        public bool DeleteAcademicYear(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM AcademicYear WHERE AcademicYearID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}
