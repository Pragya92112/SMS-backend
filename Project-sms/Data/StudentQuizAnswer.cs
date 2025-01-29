namespace Project_sms.Data
{
    public class StudentQuizAnswer
    {
        public int AnswerID { get; set; }
        public int SubmissionID { get; set; }
        public int QuestionID { get; set; }
        public int SelectedOptionID { get; set; }
        public bool IsCorrect { get; set; }
    }
}
