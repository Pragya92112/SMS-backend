namespace Project_sms.Data
{
    public class CreateQuestionOption
    {
        public int OptionID { get; set; }

        public required string OptionText { get; set; }

        public required string IsCorrect { get; set; }

        public int QuestionID { get; set; }
    }
}
