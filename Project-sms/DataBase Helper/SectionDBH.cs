using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class SectionDBH
    {

        private readonly string _connectionString;

        public SectionDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateSection> GetSectionByID(int ClassId)
        {
            var section = new List<CreateSection>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SectionId, SectionName, ClassId FROM Sections WHERE ClassId = @ClassId", conn);
                cmd.Parameters.AddWithValue("@ClassId", ClassId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    section.Add(new CreateSection
                    {
                        SectionId = (int)reader["SectionId"],
                        SectionName = reader["SectionName"].ToString(),
                        ClassId = (int)reader["ClassId"]
                    });
                }
            }
            return section;
        }


        // Method to add a new state
        public void AddSection(CreateSection section)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Sections (SectionName, ClassId) VALUES (@SectionName, @ClassId)", conn);
                cmd.Parameters.AddWithValue("@SectionName", section.SectionName);
                cmd.Parameters.AddWithValue("@ClassId", section.ClassId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void DeleteSectionById(int SectionId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Sections WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateSection GetSectionRowById(int SectionId)
        {
            CreateSection section = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SectionId,SectionName,ClassId FROM Sections WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    section = new CreateSection
                    {
                        SectionId = (int)reader["SectionId"],
                        SectionName = reader["SectionName"].ToString(),
                        ClassId = (int)reader["ClassId"]
                    };
                }
            }
            return section;
        }




        public void UpdateSection(CreateSection section)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Sections SET SectionName = @SectionName WHERE SectionId = @SectionId", conn);
                cmd.Parameters.AddWithValue("@SectionId", section.SectionId);
                cmd.Parameters.AddWithValue("@SectionName", section.SectionName);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}

