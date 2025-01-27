namespace Project_sms.Data
{
    public class QuizDetailsDto
    {
        public int QuizId { get; set; }
        public string QuizTitle { get; set; }
        public string QuizDescription { get; set; }
        public List<QuestionDto> Questions { get; set; }
    }
}
