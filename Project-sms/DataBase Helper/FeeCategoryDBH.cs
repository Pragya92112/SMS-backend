using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class FeeCategoryDBH
    {
        private readonly string _connectionString;

        public FeeCategoryDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateFeeCategory> GetAllClasses()
        {
            var fees = new List<CreateFeeCategory>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT FeeCategoryID,CategoryName,Description FROM FeeCategory", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    fees.Add(new CreateFeeCategory
                    {
                        FeeCategoryID = (int)reader["FeeCategoryID"],
                        CategoryName = reader["CategoryName"].ToString(),
                        Description = reader["Description"].ToString(),
                    });
                }
            }
            return fees;
        }

        // Method to add a new state
        public void AddFeeCategory(CreateFeeCategory feeCategory)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO FeeCategory (CategoryName,Description) VALUES (@CategoryName,@Description)", conn);
                cmd.Parameters.AddWithValue("@CategoryName", feeCategory.CategoryName);
                cmd.Parameters.AddWithValue("@Description", feeCategory.Description);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void DeleteFeeCategoryById(int FeeCategoryID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM FeeCategory WHERE FeeCategoryID = @FeeCategoryID", conn);
                cmd.Parameters.AddWithValue("@FeeCategoryID", FeeCategoryID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateFeeCategory GetFeeCategoryRowById(int FeeCategoryID)
        {
            CreateFeeCategory feeCategory = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT FeeCategoryID,CategoryName,Description FROM FeeCategory WHERE FeeCategoryID = @FeeCategoryID", conn);
                cmd.Parameters.AddWithValue("@FeeCategoryID", FeeCategoryID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    feeCategory = new CreateFeeCategory
                    {
                        FeeCategoryID = (int)reader["FeeCategoryID"],
                        CategoryName = reader["CategoryName"].ToString(),
                        Description = reader["Description"].ToString(),

                    };
                }
            }
            return feeCategory;
        }




        public void UpdateFeeCategory(CreateFeeCategory feeCategory)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE FeeCategory SET CategoryName = @CategoryName,Description = @Description WHERE FeeCategoryID = @FeeCategoryID", conn);


                cmd.Parameters.AddWithValue("@FeeCategoryID", feeCategory.FeeCategoryID);
                cmd.Parameters.AddWithValue("@CategoryName", feeCategory.CategoryName);
                cmd.Parameters.AddWithValue("@Description", feeCategory.Description);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
