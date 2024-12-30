namespace Project_sms.Data
{
    public class CreateLeaveApplicationsTeacher
    {


        public int LeaveID { get; set; }
        public required string LeaveType { get; set; }
        public required DateTime FromDate { get; set; }
        public required DateTime ToDate { get; set; }
        public required int LeaveDays { get; set; }
        public required string LeaveDiscriptions { get; set; }
        public int TeacherId { get; set; }
    }
}
