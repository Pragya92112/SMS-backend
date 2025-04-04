using Project_sms.Data;
using System.Data.SqlClient;

namespace Project_sms.DataBase_Helper
{
    public class Academic_CalenderDBH
    {
        private readonly string _connectionString;

        public Academic_CalenderDBH(string connectionString)
        {
            _connectionString = connectionString;
        }


        public List<Academic_Calender> GetAcademic_CalenderById(int AcademicYearID)
        {
            var academiccalender = new List<Academic_Calender>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT id, AcademicYearID, term, event_name,event_date, event_type,description FROM academic_calendar WHERE AcademicYearID = @AcademicYearID", conn);
                cmd.Parameters.AddWithValue("@AcademicYearID", AcademicYearID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    academiccalender.Add(new Academic_Calender
                    {
                        id = (int)reader["id"],
                        AcademicYearID = (int)reader["AcademicYearID"],
                        term = reader.GetString(reader.GetOrdinal("term")),
                        event_name = reader.GetString(reader.GetOrdinal("event_name")),
                        event_date = reader.GetDateTime(reader.GetOrdinal("event_date")),
                        event_type = reader.GetString(reader.GetOrdinal("event_type")),
                        description = reader.GetString(reader.GetOrdinal("description")),
                     


                    });
                }
            }
            return academiccalender;
        }



        public void Addacademic_calendar(Academic_Calender _Calender)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO academic_calendar " +
                    "(AcademicYearID, term, event_name, event_date,event_type,description) VALUES " +
                    "(@AcademicYearID, @term,@event_name,@event_date,@event_type,@description)", conn);

                cmd.Parameters.AddWithValue("@AcademicYearID", _Calender.AcademicYearID);
                cmd.Parameters.AddWithValue("@term", _Calender.term);
                cmd.Parameters.AddWithValue("@event_name", _Calender.event_name);
                cmd.Parameters.AddWithValue("@event_date", _Calender.event_date);
                cmd.Parameters.AddWithValue("@event_type", _Calender.event_type);
                cmd.Parameters.AddWithValue("@description", _Calender.description);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void Deleteacademic_calendarById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM academic_calendar WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public Academic_Calender GetAcademic_CalenderRowById(int id)
        {
            Academic_Calender _Calender = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT id,AcademicYearID, term, event_name, event_date, event_type,description FROM academic_calendar WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    _Calender = new Academic_Calender
                    {
                        id = (int)reader["id"],
                        AcademicYearID = (int)reader["AcademicYearID"],
                        term = reader.GetString(reader.GetOrdinal("term")),
                        event_name = reader.GetString(reader.GetOrdinal("event_name")),
                        event_date = reader.GetDateTime(reader.GetOrdinal("event_date")),
                        event_type = reader.GetString(reader.GetOrdinal("event_type")),
                        description = reader.GetString(reader.GetOrdinal("description")),


                    };
                }
            }
            return _Calender;
        }



        public void UpdateAcademic_Calender(Academic_Calender _Calender)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE academic_calendar SET" +
                    " term = @term, event_name = @event_name, event_date = @event_date, event_type = @event_type,description = @description WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", _Calender.id);
                cmd.Parameters.AddWithValue("@term", _Calender.term);
                cmd.Parameters.AddWithValue("@event_name", _Calender.event_name);
                cmd.Parameters.AddWithValue("@event_date", _Calender.event_date);
                cmd.Parameters.AddWithValue("@event_type", _Calender.event_type);
                cmd.Parameters.AddWithValue("@description", _Calender.description);


                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }




        public void AddMultipleAcademic_CalendarWithYear(int academicYearId, List<Academic_Calender> events)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                foreach (var ev in events)
                {
                    SqlCommand cmd = new SqlCommand(@"
                INSERT INTO academic_calendar 
                (AcademicYearID, term, event_name, event_date, event_type, description) 
                VALUES 
                (@AcademicYearID, @term, @event_name, @event_date, @event_type, @description)", conn);

                    cmd.Parameters.AddWithValue("@AcademicYearID", academicYearId);
                    cmd.Parameters.AddWithValue("@term", ev.term);
                    cmd.Parameters.AddWithValue("@event_name", ev.event_name);
                    cmd.Parameters.AddWithValue("@event_date", ev.event_date);
                    cmd.Parameters.AddWithValue("@event_type", ev.event_type);
                    cmd.Parameters.AddWithValue("@description", ev.description ?? string.Empty);

                    cmd.ExecuteNonQuery();
                }
            }
        }






    }
}
