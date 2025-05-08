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

        public List<GETFeeStructureDTO> GetAll()
        {
            var list = new List<GETFeeStructureDTO>();
            using var connection = new SqlConnection(_connectionString);
            var query = @"
        SELECT 
            fs.FeeStructureId,
            fs.ClassId,
            c.ClassName,
            fs.academicYearId,
            ay.yearName,
            fs.AdmissionFee,
            fs.MonthlyFeeAmount,
            fs.LateFeePerMonth,
            fs.DiscountAllowed
        FROM FeeStructure fs
        JOIN Classes c ON fs.ClassId = c.ClassId
        JOIN AcademicYear ay ON fs.academicYearId = ay.academicYearId";

            using var command = new SqlCommand(query, connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new GETFeeStructureDTO
                {
                    FeeStructureId = reader.GetInt32(0),
                    ClassId = reader.GetInt32(1),
                    ClassName = reader.GetString(2),
                    AcademicYearId = reader.GetInt32(3),
                    AcademicYearName = reader.GetString(4),
                    AdmissionFee = reader.GetDecimal(5),
                    MonthlyFeeAmount = reader.GetDecimal(6),
                    LateFeePerMonth = reader.GetDecimal(7),
                    DiscountAllowed = reader.GetDecimal(8)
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




        public FeeStructure GetByClassId(int classId)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT * FROM FeeStructure WHERE ClassId = @ClassId";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClassId", classId);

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


    }
}
