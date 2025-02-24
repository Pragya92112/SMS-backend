using Project_sms.Data;
using System.Data.SqlClient;
using System.Data;

namespace Project_sms.DataBase_Helper
{
    public class RoleDBH
    {
        private readonly string _connectionString;

        public RoleDBH(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all Roles
        public List<RoleModel> GetAllRoles()
        {
            var roles = new List<RoleModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT RoleId,RoleName FROM Roles", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    roles.Add(new RoleModel
                    {
                        RoleId = (int)reader["RoleId"],
                        RoleName = reader["RoleName"].ToString()
                    });
                }
            }
            return roles;
        }

        // Method to add a new state
        public void AddRoles(RoleModel roles)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Roles (RoleName) VALUES (@RoleName)", conn);
                cmd.Parameters.AddWithValue("@RoleName", roles.RoleName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void DeleteRoleById(int RoleId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Roles WHERE RoleId = @RoleId", conn);
                cmd.Parameters.AddWithValue("@RoleId", RoleId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public RoleModel GetRolesRowById(int RoleId)
        {
            RoleModel roles = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT RoleId,RoleName FROM Roles WHERE RoleId = @RoleId", conn);
                cmd.Parameters.AddWithValue("@RoleId", RoleId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    roles = new RoleModel
                    {
                        RoleId = (int)reader["RoleId"],
                        RoleName = reader["RoleName"].ToString(),
                    };
                }
            }
            return roles;
        }




        public void UpdateRoles(RoleModel roles)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Roles SET RoleName = @RoleName WHERE RoleId = @RoleId", conn);


                cmd.Parameters.AddWithValue("@RoleId", roles.RoleId);
                cmd.Parameters.AddWithValue("@RoleName", roles.RoleName);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



    }

}

