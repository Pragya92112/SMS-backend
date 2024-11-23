using Project_sms.Data;
using System.Data.SqlClient;
using static System.Collections.Specialized.BitVector32;

namespace Project_sms.DataBase_Helper
{
    public class FeeStructureDetailsDBH
    {
        private readonly string _connectionString;

        public FeeStructureDetailsDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateFeeStructureDetails> GetFeeStructureDetailsByID(int feeStructureID, int feeCategoryID)
        {
            var fees = new List<CreateFeeStructureDetails>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT FeeStructureDetailID, FeeStructureID, FeeCategoryID, Amount " +
                               "FROM FeeStructureDetails " +
                               "WHERE FeeStructureID = @FeeStructureID AND FeeCategoryID = @FeeCategoryID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FeeStructureID", feeStructureID);
                    cmd.Parameters.AddWithValue("@FeeCategoryID", feeCategoryID);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fees.Add(new CreateFeeStructureDetails
                            {
                                FeeStructureDetailID = reader.GetInt32(reader.GetOrdinal("FeeStructureDetailID")),
                                FeeStructureID = reader.GetInt32(reader.GetOrdinal("FeeStructureID")),
                                FeeCategoryID = reader.GetInt32(reader.GetOrdinal("FeeCategoryID")),
                                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")) // Ensure correct data type
                            });
                        }
                    }
                }
            }

            return fees;
        }



        // Method to add a new state
        public void AddFeeStructureDetails(CreateFeeStructureDetails feeStructureDetails)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO FeeStructureDetails (FeeStructureID, FeeCategoryID,Amount) VALUES (@FeeStructureID, @FeeCategoryID,@Amount)", conn);
                cmd.Parameters.AddWithValue("@FeeStructureID", feeStructureDetails.FeeStructureID);
                cmd.Parameters.AddWithValue("@FeeCategoryID", feeStructureDetails.FeeCategoryID);
                cmd.Parameters.AddWithValue("@Amount", feeStructureDetails.Amount);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteFeeStructureDetailsById(int FeeStructureDetailID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM FeeStructureDetails WHERE FeeStructureDetailID = @FeeStructureDetailID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureDetailID", FeeStructureDetailID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateFeeStructureDetails GetFeeStructureDetailsRowById(int FeeStructureDetailID)
        {
            CreateFeeStructureDetails feeStructureDetails = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT FeeStructureDetailID,FeeStructureID,FeeCategoryID,Amount FROM FeeStructureDetails WHERE FeeStructureDetailID = @FeeStructureDetailID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureDetailID", FeeStructureDetailID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    feeStructureDetails = new CreateFeeStructureDetails
                    {
                        FeeStructureDetailID = (int)reader["FeeStructureDetailID"],
                        FeeStructureID = (int)reader["FeeStructureID"],
                        FeeCategoryID = (int)reader["FeeCategoryID"],
                        Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),

                    };
                }
            }
            return feeStructureDetails;
        }




        public void UpdateFeeStructureDetails(CreateFeeStructureDetails feeStructureDetails)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE FeeStructureDetails SET Amount = @Amount WHERE FeeStructureDetailID = @FeeStructureDetailID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureDetailID", feeStructureDetails.FeeStructureDetailID);
                cmd.Parameters.AddWithValue("@Amount", feeStructureDetails.Amount);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
