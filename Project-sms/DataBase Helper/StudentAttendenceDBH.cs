using System.Data.SqlClient;
using System.Dynamic;

namespace Project_sms.DataBase_Helper
{
    public class StudentAttendenceDBH
    {

        private readonly string _connectionString;

        public StudentAttendenceDBH(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<IEnumerable<dynamic>> GetDataAsync(string query, Dictionary<string, object> parameters)
        {
            var results = new List<dynamic>();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(query, connection))
                {
                    foreach (var parameter in parameters)
                    {
                        command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                    }

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader[i];
                            }
                            results.Add(row);
                        }
                    }
                }
            }
            return results;
        }

    }
}
