using System.Data.SqlClient;
using System.Data;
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

        // Method to get districts by state ID
        public List<FeeStructureModel> GetFeeStructureByClassId(int ClassID)
        {
            var feeStructures = new List<FeeStructureModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT FeeStructureId, ClassID, AcademicYear ,MonthlyFee ,AdmissionFee ,LateFee FROM FeeStructure WHERE ClassID = @ClassID", conn);
                cmd.Parameters.AddWithValue("@ClassID", ClassID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    feeStructures.Add(new FeeStructureModel
                    {
                        FeeStructureId = (int)reader["FeeStructureId"],
                        ClassID = (int)reader["ClassID"],
                        AcademicYear = (int)reader["AcademicYear"],
                        MonthlyFee = Convert.ToDecimal(reader["MonthlyFee"]),
                        AdmissionFee = Convert.ToDecimal(reader["AdmissionFee"]),
                        LateFee = Convert.ToDecimal(reader["LateFee"]),


                    });
                }
            }
            return feeStructures;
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

