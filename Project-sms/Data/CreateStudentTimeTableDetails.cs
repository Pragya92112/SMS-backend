namespace Project_sms.Data
{
    public class CreateStudentTimeTableDetails
    {
        public int TimetableDetailsId { get; set; }
        public string Day { get; set; }

        public string Time { get; set; }

        public int TeacherId { get; set; }
        public string Subject { get; set; }

        public int SectionId { get; set; }

    }
}
