namespace Project_sms.Data
{
    public class QuestionWithOptions
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public List<Option> Options { get; set; }
    }
}
