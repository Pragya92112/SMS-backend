namespace Project_sms.Data
{
    public class CreateAdmin
    {

        public int EnrollmentNumber { get; set; }
        public string Name { get; set; }
        public IFormFile ImagePath { get; set; }
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Pincode { get; set; }


    }
}
