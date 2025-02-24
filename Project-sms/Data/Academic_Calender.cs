namespace Project_sms.Data
{
    public class Academic_Calender
    {
        public int id { get; set; }

        public int AcademicYearID { get; set; }

        public string term { get; set; }

        public string event_name { get; set; }

        public DateTime event_date { get; set; }


        public string event_type { get; set; }


        public string description { get; set; }
    }
}