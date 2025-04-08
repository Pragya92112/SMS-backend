using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Project_sms.Data;

namespace Project_sms.DataBase_Helper
{
    public class FeeStructureDBH
    {
        private readonly string _connectionString;

        public FeeStructureDBH(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void Add(FeeStructure model)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"INSERT INTO FeeStructure (ClassId, AcademicYearId, AdmissionFee, MonthlyFeeAmount, LateFeePerMonth, DiscountAllowed) 
                          VALUES (@ClassId, @AcademicYearId, @AdmissionFee, @MonthlyFeeAmount, @LateFeePerMonth, @DiscountAllowed)";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClassId", model.ClassId);
            command.Parameters.AddWithValue("@AcademicYearId", model.AcademicYearId);
            command.Parameters.AddWithValue("@AdmissionFee", model.AdmissionFee);
            command.Parameters.AddWithValue("@MonthlyFeeAmount", model.MonthlyFeeAmount);
            command.Parameters.AddWithValue("@LateFeePerMonth", model.LateFeePerMonth);
            command.Parameters.AddWithValue("@DiscountAllowed", model.DiscountAllowed);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<FeeStructure> GetAll()
        {
            var list = new List<FeeStructure>();
            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT * FROM FeeStructure";
            using var command = new SqlCommand(query, connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new FeeStructure
                {
                    FeeStructureId = reader.GetInt32(0),
                    ClassId = reader.GetInt32(1),
                    AcademicYearId = reader.GetInt32(2),
                    AdmissionFee = reader.GetDecimal(3),
                    MonthlyFeeAmount = reader.GetDecimal(4),
                    LateFeePerMonth = reader.GetDecimal(5),
                    DiscountAllowed = reader.GetDecimal(6)
                });
            }
            return list;
        }

        public FeeStructure GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT * FROM FeeStructure WHERE FeeStructureId = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new FeeStructure
                {
                    FeeStructureId = reader.GetInt32(0),
                    ClassId = reader.GetInt32(1),
                    AcademicYearId = reader.GetInt32(2),
                    AdmissionFee = reader.GetDecimal(3),
                    MonthlyFeeAmount = reader.GetDecimal(4),
                    LateFeePerMonth = reader.GetDecimal(5),
                    DiscountAllowed = reader.GetDecimal(6)
                };
            }
            return null;
        }

        public void Update(FeeStructure model)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"UPDATE FeeStructure SET 
                          ClassId = @ClassId,
                          AcademicYearId = @AcademicYearId,
                          AdmissionFee = @AdmissionFee,
                          MonthlyFeeAmount = @MonthlyFeeAmount,
                          LateFeePerMonth = @LateFeePerMonth,
                          DiscountAllowed = @DiscountAllowed
                          WHERE FeeStructureId = @FeeStructureId";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClassId", model.ClassId);
            command.Parameters.AddWithValue("@AcademicYearId", model.AcademicYearId);
            command.Parameters.AddWithValue("@AdmissionFee", model.AdmissionFee);
            command.Parameters.AddWithValue("@MonthlyFeeAmount", model.MonthlyFeeAmount);
            command.Parameters.AddWithValue("@LateFeePerMonth", model.LateFeePerMonth);
            command.Parameters.AddWithValue("@DiscountAllowed", model.DiscountAllowed);
            command.Parameters.AddWithValue("@FeeStructureId", model.FeeStructureId);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public bool Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "DELETE FROM FeeStructure WHERE FeeStructureId = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
    }
}
