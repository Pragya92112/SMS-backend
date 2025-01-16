namespace Project_sms.Data
{
    public class AddQuestionsRequest
    {
        public int QuizId { get; set; }
        public List<QuestionWithOptions> Questions { get; set; }
    }
}
