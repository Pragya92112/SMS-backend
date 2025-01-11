namespace Project_sms.Data
{
    public class StudentTimeTableDetailsRequest
    {
        public List<CreateStudentTimeTableDetails> TimeTableDetailsList { get; set; }
        public int SectionId { get; set; }
    }
}
