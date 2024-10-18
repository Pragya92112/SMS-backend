namespace Project_sms.Data
{
    public class CreateStudentNotification
    {

        public int NotificationID { get; set; }

        public string NotificationTopic { get; set; }

        public required string NotificationText { get; set; }
    }
}
