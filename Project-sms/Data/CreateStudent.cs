namespace Project_sms.Data
{
    public class CreateStudent
    {
        public required string Name { get; set; }
        public int Age { get; set; }
        public required string  Class { get; set; }
        public required string Section { get; set; }
        public required string Email { get; set; }
        public required string Mobile { get; set; }
        public required string FatherName { get; set; }

     //   public string Password { get; set; }
     //   public DateTime EnrollmentDate { get; set; }
    }
}
