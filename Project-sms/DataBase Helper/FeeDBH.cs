using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Project_sms.Data;

namespace Project_sms.DataBase_Helper
{
    public class FeeDBH
    {
        private readonly string _connectionString;

        public FeeDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool SubmitAdmissionFee(AdmissionFeePaymentModel model, out decimal admissionFee, out string receiptNo)
        {
            admissionFee = 0;
            receiptNo = string.Empty;

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            // Step 0: Check if admission fee is already paid
            var checkQuery = @"SELECT COUNT(1) FROM FeeLedger WHERE EnrollmentNumber = @EnrollmentNumber AND AcademicYearId = @AcademicYearId AND IsAdmissionFee = 1";
            using (var checkCmd = new SqlCommand(checkQuery, connection))
            {
                checkCmd.Parameters.AddWithValue("@EnrollmentNumber", model.EnrollmentNumber);
                checkCmd.Parameters.AddWithValue("@AcademicYearId", model.AcademicYearId);

                var exists = (int)checkCmd.ExecuteScalar();
                if (exists > 0)
                {
                    return false;
                }
            }

            // Step 1: Get admission fee from structure
            var feeQuery = "SELECT AdmissionFee FROM FeeStructure WHERE ClassId = @ClassId AND AcademicYearId = @AcademicYearId";
            using var feeCmd = new SqlCommand(feeQuery, connection);
            feeCmd.Parameters.AddWithValue("@ClassId", model.ClassId);
            feeCmd.Parameters.AddWithValue("@AcademicYearId", model.AcademicYearId);

            var feeResult = feeCmd.ExecuteScalar();
            if (feeResult == null)
            {
                return false;
            }

            admissionFee = Convert.ToDecimal(feeResult);

            // Step 2: Generate unique ReceiptNo
            receiptNo = $"SMS-{DateTime.Now:yyyy}-{model.EnrollmentNumber}-ADM";

            // Step 3: Insert into FeeLedger
            var insertQuery = @"
                INSERT INTO FeeLedger
                (EnrollmentNumber, AcademicYearId, ClassId, MonthName, Year, MonthlyFee, LateFee, Discount, AmountPaid, PaymentDate, ReceiptNo, IsAdmissionFee)
                VALUES
                (@EnrollmentNumber, @AcademicYearId, @ClassId, NULL, NULL, 0, 0, 0, @AmountPaid, GETDATE(), @ReceiptNo, 1)";

            using var insertCmd = new SqlCommand(insertQuery, connection);
            insertCmd.Parameters.AddWithValue("@EnrollmentNumber", model.EnrollmentNumber);
            insertCmd.Parameters.AddWithValue("@AcademicYearId", model.AcademicYearId);
            insertCmd.Parameters.AddWithValue("@ClassId", model.ClassId);
            insertCmd.Parameters.AddWithValue("@AmountPaid", admissionFee);
            insertCmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);

            insertCmd.ExecuteNonQuery();
            return true;
        }

        public AdmissionFeeReceiptModel GetAdmissionFeeReceipt(int enrollmentNumber)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT TOP 1 
                    fl.ReceiptNo,
                    s.EnrollmentNumber,
                    s.StudentName,
                    c.ClassName,
                    sec.SectionName,
                    fl.AmountPaid,
                    fl.PaymentDate
                FROM FeeLedger fl
                INNER JOIN RegisterStudent s ON fl.EnrollmentNumber = s.EnrollmentNumber
                INNER JOIN Sections sec ON s.SectionId = sec.SectionId
                INNER JOIN Classes c ON sec.ClassId = c.ClassId
                WHERE fl.EnrollmentNumber = @EnrollmentNumber AND fl.IsAdmissionFee = 1
                ORDER BY fl.PaymentDate DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@EnrollmentNumber", enrollmentNumber);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new AdmissionFeeReceiptModel
                {
                    ReceiptNo = reader.GetString(0),
                    EnrollmentNumber = reader.GetInt32(1),
                    StudentName = reader.GetString(2),
                    ClassName = reader.GetString(3),
                    SectionName = reader.GetString(4),
                    AmountPaid = reader.GetDecimal(5),
                    PaymentDate = reader.GetDateTime(6)
                };
            }

            return null;
        }
    }
}