using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class FeeStructuresDBH
    {
        private readonly string _connectionString;

        public FeeStructuresDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateFeeStructures>GetFeeStructursByID(int ClassId,int FeeCategoryID)
        {
            var fees = new List<CreateFeeStructures>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT FeeStructureID, ClassId, FeeCategoryID, FeeAmount " +
                               "FROM FeeStructures " +
                               "WHERE ClassId = @ClassId AND FeeCategoryID = @FeeCategoryID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ClassId", ClassId);
                    cmd.Parameters.AddWithValue("@FeeCategoryID", FeeCategoryID);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fees.Add(new CreateFeeStructures
                            {
                                FeeStructureID = reader.GetInt32(reader.GetOrdinal("FeeStructureID")),
                                ClassId = reader.GetInt32(reader.GetOrdinal("ClassId")),
                                FeeCategoryID = reader.GetInt32(reader.GetOrdinal("FeeCategoryID")),
                                FeeAmount = reader.GetDecimal(reader.GetOrdinal("FeeAmount")) // Ensure correct data type
                            });
                        }
                    }
                }
            }

            return fees;
        }



        // Method to add a new state
        public void AddFeeStructures(CreateFeeStructures feeStructures)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO FeeStructures (FeeStructureID,ClassId,FeeCategoryID,FeeAmount) VALUES (@FeeStructureID,@ClassId, @FeeCategoryID,@FeeAmount)", conn);
                cmd.Parameters.AddWithValue("@FeeStructureID", feeStructures.FeeStructureID);
                cmd.Parameters.AddWithValue("@ClassId", feeStructures.ClassId);
                cmd.Parameters.AddWithValue("@FeeCategoryID", feeStructures.FeeCategoryID);
                cmd.Parameters.AddWithValue("@FeeAmount", feeStructures.FeeAmount);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteFeeStructuresById(int FeeStructureID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM FeeStructures WHERE FeeStructureID = @FeeStructureID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureID", FeeStructureID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateFeeStructures GetFeeStructuresRowById(int FeeStructureID)
        {
            CreateFeeStructures feeStructures = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT FeeStructureID,ClassId,FeeCategoryID,FeeAmount FROM FeeStructures WHERE FeeStructureID = @FeeStructureID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureID", FeeStructureID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    feeStructures = new CreateFeeStructures
                    {
                        FeeStructureID = (int)reader["FeeStructureID"],
                        ClassId = (int)reader["ClassId"],
                        FeeCategoryID = (int)reader["FeeCategoryID"],
                        FeeAmount = reader.GetDecimal(reader.GetOrdinal("FeeAmount")),

                    };
                }
            }
            return feeStructures;
        }




        public void UpdateFeeStructures(CreateFeeStructures feeStructures)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE FeeStructures SET FeeAmount = @FeeAmount WHERE FeeStructureID = @FeeStructureID", conn);
                cmd.Parameters.AddWithValue("@FeeStructureID", feeStructures.FeeStructureID);
                cmd.Parameters.AddWithValue("@FeeAmount", feeStructures.FeeAmount);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
