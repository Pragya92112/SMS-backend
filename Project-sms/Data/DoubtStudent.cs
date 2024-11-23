namespace Project_sms.Data
{
    public class DoubtStudent
    {

        public int DoubtId { get; set; }

        public required string DoubtText { get; set; }


        public required string CreatedAt { get; set; }
        
        
        public int EnrollmentNumber { get; set; }
    }
}
