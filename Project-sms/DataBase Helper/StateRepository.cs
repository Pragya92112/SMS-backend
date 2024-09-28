using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class StateRepository
    {
        private readonly string _connectionString;

        public StateRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to get all states
        public List<State> GetAllStates()
        {
            var states = new List<State>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT StateId, StateName FROM States", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    states.Add(new State
                    {
                        StateId = (int)reader["StateId"],
                        StateName = reader["StateName"].ToString()
                    });
                }
            }
            return states;
        }

        // Method to add a new state
        public void AddState(State state)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO States (StateName) VALUES (@StateName)", conn);
                cmd.Parameters.AddWithValue("@StateName", state.StateName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
