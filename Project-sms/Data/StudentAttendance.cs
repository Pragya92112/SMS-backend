namespace Project_sms.Data
{
    public class StudentAttendance
    {
        public int AttendanceId { get; set; }
        public int EnrollmentNumber { get; set; }
        public int SectionId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
    }
}
