using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class DistrictRepository
    {
        private readonly string _connectionString;

        public DistrictRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get districts by state ID
        public List<District> GetDistrictsByStateId(int stateId)
        {
            var districts = new List<District>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT DistrictId, DistrictName, StateId FROM Districts WHERE StateId = @StateId", conn);
                cmd.Parameters.AddWithValue("@StateId", stateId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    districts.Add(new District
                    {
                        DistrictId = (int)reader["DistrictId"],  // Correct column name
                        DistrictName = reader["DistrictName"].ToString(),
                        StateId = (int)reader["StateId"]  // Access the correct column here
                    });
                }
            }
            return districts;
        }


        // Method to add a new district
        public void AddDistrict(District district)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Districts (DistrictName, StateId) VALUES (@DistrictName, @StateId)", conn);
                cmd.Parameters.AddWithValue("@DistrictName", district.DistrictName);
                cmd.Parameters.AddWithValue("@StateId", district.StateId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}

