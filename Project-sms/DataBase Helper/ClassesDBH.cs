using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class ClassesDBH
    {
        private readonly string _connectionString;

        public ClassesDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Classes
        public List<CreateClasses> GetAllClasses()
        {
            var classes = new List<CreateClasses>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ClassId, ClassName FROM Classes", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    classes.Add(new CreateClasses
                    {
                        ClassId = (int)reader["ClassId"],
                        ClassName = reader["ClassName"].ToString()
                    });
                }
            }
            return classes;
        }

        // Method to add a new state
        public void AddClasses(CreateClasses classes)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Classes (ClassName) VALUES (@ClassName)", conn);
                cmd.Parameters.AddWithValue("@ClassName", classes.ClassName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void DeleteClassesById(int ClassId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Classes WHERE ClassId = @ClassId", conn);
                cmd.Parameters.AddWithValue("@ClassId", ClassId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public CreateClasses GetClassesRowById(int ClassId)
        {
            CreateClasses classes = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ClassId,ClassName FROM Classes WHERE ClassId = @ClassId", conn);
                cmd.Parameters.AddWithValue("@ClassId", ClassId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    classes = new CreateClasses
                    {
                        ClassId = (int)reader["ClassId"],
                        ClassName = reader["ClassName"].ToString(),
                    };
                }
            }
            return classes;
        }




        public void UpdateClasses(CreateClasses classes)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Classes SET ClassName = @ClassName WHERE ClassId = @ClassId", conn);


                cmd.Parameters.AddWithValue("@ClassId", classes.ClassId);
                cmd.Parameters.AddWithValue("@ClassName", classes.ClassName);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }




    }
}

