namespace Project_sms.Data
{
    public class AttendanceByDateRequest
    {
        public int SectionId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public List<StudentAttendance> AttendanceRecords { get; set; }
    }
}
