namespace Project_sms.Data
{
    public class QuestionDto
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public List<OptionDto> Options { get; set; }
    }
}
