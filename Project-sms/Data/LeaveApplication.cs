namespace Project_sms.Data
{
    public class LeaveApplication
    {
        public required string LeaveType { get; set; }
        public required DateTime FromDate { get; set; }
        public required DateTime ToDate { get; set; }
        public required int LeaveDays { get; set; }
        public required string LeaveGround { get; set; }
    }
}
