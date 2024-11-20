using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class FeeStructureDBH
    {
        private readonly string _connectionString;

        public FeeStructureDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateFeeStructure>GetFeeStructureByID(int ClassId)
        {
            var fees = new List<CreateFeeStructure>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT FeeStructureID,ClassId,AcademicYear,TotalFeeAmount,Description FROM FeeStructure WHERE ClassId = @ClassId", conn);
                cmd.Parameters.AddWithValue("@ClassId", ClassId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    fees.Add(new CreateFeeStructure
                    {
                        FeeStructureID = (int)reader["FeeStructureID"],
                        ClassId = (int)reader["ClassId"],
                        AcademicYear = reader["AcademicYear"].ToString(),
                        TotalFeeAmount = reader.GetDecimal(reader.GetOrdinal("TotalFeeAmount")),
                        Description = reader["Description"].ToString(),
                    });
                }
            }
            return fees;
        }



        public void AddFeeStructure(CreateFeeStructure feeStructure)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {

                SqlCommand cmd = new SqlCommand("INSERT INTO FeeStructure (ClassId,AcademicYear,TotalFeeAmount,Description) VALUES (@ClassId,@AcademicYear,@TotalFeeAmount,@Description)", conn);

                cmd.Parameters.AddWithValue("@ClassId", feeStructure.ClassId);
                cmd.Parameters.AddWithValue("@AcademicYear", feeStructure.AcademicYear);
                cmd.Parameters.AddWithValue("@TotalFeeAmount", feeStructure.TotalFeeAmount);
                cmd.Parameters.AddWithValue("@Description", feeStructure.Description);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteFeeStructureById(int FeeStructureID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM FeeStructure WHERE FeeStructureID = @FeeStructureID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureID", FeeStructureID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateFeeStructure GetFeeStructureRowById(int FeeStructureID)
        {
            CreateFeeStructure feeStructure = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT FeeStructureID,ClassId,AcademicYear,TotalFeeAmount,Description FROM FeeStructure WHERE FeeStructureID = @FeeStructureID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureID", FeeStructureID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    feeStructure = new CreateFeeStructure
                    {
                        FeeStructureID = (int)reader["FeeStructureID"],
                        ClassId = (int)reader["ClassId"],
                        AcademicYear = reader["AcademicYear"].ToString(),
                        TotalFeeAmount = reader.GetDecimal(reader.GetOrdinal("TotalFeeAmount")),
                        Description = reader["Description"].ToString(),
                        
                    };
                }
            }
            return feeStructure;
        }




        public void UpdateFeeStructure(CreateFeeStructure feeStructure)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE FeeStructure SET AcademicYear = @AcademicYear,TotalFeeAmount = @TotalFeeAmount,Description = @Description WHERE FeeStructureID = @FeeStructureID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureID", feeStructure.FeeStructureID);
                cmd.Parameters.AddWithValue("@AcademicYear", feeStructure.AcademicYear);
                cmd.Parameters.AddWithValue("@TotalFeeAmount", feeStructure.TotalFeeAmount);
                cmd.Parameters.AddWithValue("@Description", feeStructure.Description);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
