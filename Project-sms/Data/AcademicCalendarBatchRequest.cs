namespace Project_sms.Data
{
    public class AcademicCalendarBatchRequest
    {
        public int AcademicYearID { get; set; }
        public List<Academic_Calender> Events { get; set; }
    }
}
