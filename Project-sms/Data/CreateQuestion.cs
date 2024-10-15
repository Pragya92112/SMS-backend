namespace Project_sms.Data
{
    public class CreateQuestion
    {
        public int QuestionID { get; set; }

        public required string QuestionText { get; set; }

        public int QuizID { get; set; }
    }
}
