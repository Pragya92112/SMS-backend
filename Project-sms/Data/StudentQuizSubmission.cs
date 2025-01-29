namespace Project_sms.Data
{
    public class StudentQuizSubmission
    {
        public int SubmissionID { get; set; }
        public int EnrollmentNumber { get; set; }
        public int QuizID { get; set; }
        public DateTime SubmissionDate { get; set; }
        public int TotalMarks { get; set; }
        public List<StudentQuizAnswer> Answers { get; set; }
    }
}
