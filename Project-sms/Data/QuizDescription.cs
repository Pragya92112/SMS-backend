namespace Project_sms.Data
{
    public class QuizDescriptions
    {
        public int QuizId { get; set; }
        public string QuizTitle { get; set; }
        public string QuizDescription { get; set; }
        public DateTime CreatedDate { get; set; }
        public int SubjectId { get; set; }
    }
}
