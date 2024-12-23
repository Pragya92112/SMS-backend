namespace Project_sms.Data
{
    public class AddMultipleTopicsRequest
    {
        public int SubjectId { get; set; } // Single SubjectId for all topics
        public List<string> TopicNames { get; set; } // List of topic names
    }
}
