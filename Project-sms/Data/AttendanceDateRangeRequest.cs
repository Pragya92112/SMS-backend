namespace Project_sms.Data
{
    public class AttendanceDateRangeRequest
    {
        public int EnrollmentNumber { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
