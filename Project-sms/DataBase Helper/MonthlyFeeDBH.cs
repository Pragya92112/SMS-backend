using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class MonthlyFeeDBH
    {
        private readonly string _connectionString;

        public MonthlyFeeDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool SaveMonthlyFee(FeeLedger fee)
        {
            string query = @"INSERT INTO FeeLedger (
                            EnrollmentNumber, AcademicYearId, ClassId, MonthName, Year, MonthlyFee,
                            LateFee, Discount, AmountPaid, PaymentDate, ReceiptNo, IsAdmissionFee)
                         VALUES (
                            @EnrollmentNumber, @AcademicYearId, @ClassId, @MonthName, @Year, @MonthlyFee,
                            @LateFee, @Discount, @AmountPaid, @PaymentDate, @ReceiptNo, @IsAdmissionFee)";

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@EnrollmentNumber", fee.EnrollmentNumber),
            new SqlParameter("@AcademicYearId", fee.AcademicYearId),
            new SqlParameter("@ClassId", fee.ClassId),
            new SqlParameter("@MonthName", fee.MonthName),
            new SqlParameter("@Year", fee.Year),
            new SqlParameter("@MonthlyFee", fee.MonthlyFee),
            new SqlParameter("@LateFee", fee.LateFee),
            new SqlParameter("@Discount", fee.Discount),
            new SqlParameter("@AmountPaid", fee.AmountPaid),
            new SqlParameter("@PaymentDate", fee.PaymentDate),
            new SqlParameter("@ReceiptNo", fee.ReceiptNo),
            new SqlParameter("@IsAdmissionFee", fee.IsAdmissionFee)
            };

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddRange(parameters);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            return result > 0;
        }




        public List<FeeLedger> GetMonthlyFeeByEnrollment(int enrollmentNumber)
        {
            List<FeeLedger> fees = new();

            string query = "SELECT * FROM FeeLedger WHERE EnrollmentNumber = @EnrollmentNumber AND IsAdmissionFee = 0 ORDER BY Year DESC, MonthName DESC";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                fees.Add(new FeeLedger
                {
                    FeeId = Convert.ToInt32(reader["FeeId"]),
                    EnrollmentNumber = Convert.ToInt32(reader["EnrollmentNumber"]),
                    AcademicYearId = Convert.ToInt32(reader["AcademicYearId"]),
                    ClassId = Convert.ToInt32(reader["ClassId"]),
                    MonthName = reader["MonthName"].ToString(),
                    Year = Convert.ToInt32(reader["Year"]),
                    MonthlyFee = Convert.ToDecimal(reader["MonthlyFee"]),
                    LateFee = Convert.ToDecimal(reader["LateFee"]),
                    Discount = Convert.ToDecimal(reader["Discount"]),
                    AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                    PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                    ReceiptNo = reader["ReceiptNo"].ToString(),
                    IsAdmissionFee = Convert.ToBoolean(reader["IsAdmissionFee"])
                });
            }

            return fees;
        }


        public List<FeeLedger> GetMonthlyFeeFiltered(int enrollmentNumber, string? month = null, int? year = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            List<FeeLedger> fees = new();
            List<string> conditions = new() { "EnrollmentNumber = @EnrollmentNumber", "IsAdmissionFee = 0" };
            List<SqlParameter> parameters = new() { new SqlParameter("@EnrollmentNumber", enrollmentNumber) };

            if (!string.IsNullOrEmpty(month))
            {
                conditions.Add("MonthName = @MonthName");
                parameters.Add(new SqlParameter("@MonthName", month));
            }

            if (year.HasValue)
            {
                conditions.Add("Year = @Year");
                parameters.Add(new SqlParameter("@Year", year.Value));
            }

            if (startDate.HasValue && endDate.HasValue)
            {
                conditions.Add("PaymentDate BETWEEN @StartDate AND @EndDate");
                parameters.Add(new SqlParameter("@StartDate", startDate.Value));
                parameters.Add(new SqlParameter("@EndDate", endDate.Value));
            }

            string whereClause = string.Join(" AND ", conditions);
            string query = $"SELECT * FROM FeeLedger WHERE {whereClause} ORDER BY Year DESC, MonthName DESC";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddRange(parameters.ToArray());

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                fees.Add(new FeeLedger
                {
                    FeeId = Convert.ToInt32(reader["FeeId"]),
                    EnrollmentNumber = Convert.ToInt32(reader["EnrollmentNumber"]),
                    AcademicYearId = Convert.ToInt32(reader["AcademicYearId"]),
                    ClassId = Convert.ToInt32(reader["ClassId"]),
                    MonthName = reader["MonthName"].ToString(),
                    Year = Convert.ToInt32(reader["Year"]),
                    MonthlyFee = Convert.ToDecimal(reader["MonthlyFee"]),
                    LateFee = Convert.ToDecimal(reader["LateFee"]),
                    Discount = Convert.ToDecimal(reader["Discount"]),
                    AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                    PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                    ReceiptNo = reader["ReceiptNo"].ToString(),
                    IsAdmissionFee = Convert.ToBoolean(reader["IsAdmissionFee"])
                });
            }

            return fees;
        }

        public FeeLedger? GetPreviousMonthPayment(int enrollmentNumber, string currentMonth, int year)
        {
            string query = @"SELECT TOP 1 * FROM FeeLedger 
                     WHERE EnrollmentNumber = @EnrollmentNumber AND IsAdmissionFee = 0 
                     AND (Year < @Year OR (Year = @Year AND MonthName < @MonthName))
                     ORDER BY Year DESC, FeeId DESC";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);
            cmd.Parameters.AddWithValue("@MonthName", currentMonth);
            cmd.Parameters.AddWithValue("@Year", year);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new FeeLedger
                {
                    FeeId = Convert.ToInt32(reader["FeeId"]),
                    EnrollmentNumber = Convert.ToInt32(reader["EnrollmentNumber"]),
                    AcademicYearId = Convert.ToInt32(reader["AcademicYearId"]),
                    ClassId = Convert.ToInt32(reader["ClassId"]),
                    MonthName = reader["MonthName"].ToString(),
                    Year = Convert.ToInt32(reader["Year"]),
                    MonthlyFee = Convert.ToDecimal(reader["MonthlyFee"]),
                    LateFee = Convert.ToDecimal(reader["LateFee"]),
                    Discount = Convert.ToDecimal(reader["Discount"]),
                    AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                    PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                    ReceiptNo = reader["ReceiptNo"].ToString(),
                    IsAdmissionFee = Convert.ToBoolean(reader["IsAdmissionFee"])
                };
            }

            return null;
        }

        public FeeLedger? GetFeeById(int feeId)
        {
            string query = "SELECT * FROM FeeLedger WHERE FeeId = @FeeId";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FeeId", feeId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new FeeLedger
                {
                    FeeId = reader["FeeId"] != DBNull.Value ? Convert.ToInt32(reader["FeeId"]) : 0,
                    EnrollmentNumber = reader["EnrollmentNumber"] != DBNull.Value ? Convert.ToInt32(reader["EnrollmentNumber"]) : 0,
                    AcademicYearId = reader["AcademicYearId"] != DBNull.Value ? Convert.ToInt32(reader["AcademicYearId"]) : 0,
                    ClassId = reader["ClassId"] != DBNull.Value ? Convert.ToInt32(reader["ClassId"]) : 0,
                    MonthName = reader["MonthName"]?.ToString() ?? "",
                    Year = reader["Year"] != DBNull.Value ? Convert.ToInt32(reader["Year"]) : 0,
                    MonthlyFee = reader["MonthlyFee"] != DBNull.Value ? Convert.ToDecimal(reader["MonthlyFee"]) : 0,
                    LateFee = reader["LateFee"] != DBNull.Value ? Convert.ToDecimal(reader["LateFee"]) : 0,
                    Discount = reader["Discount"] != DBNull.Value ? Convert.ToDecimal(reader["Discount"]) : 0,
                    AmountPaid = reader["AmountPaid"] != DBNull.Value ? Convert.ToDecimal(reader["AmountPaid"]) : 0,
                    PaymentDate = reader["PaymentDate"] != DBNull.Value ? Convert.ToDateTime(reader["PaymentDate"]) : DateTime.MinValue,
                    ReceiptNo = reader["ReceiptNo"]?.ToString() ?? "",
                    IsAdmissionFee = reader["IsAdmissionFee"] != DBNull.Value && Convert.ToBoolean(reader["IsAdmissionFee"])
                };
            }

            return null;
        }


    }

}

