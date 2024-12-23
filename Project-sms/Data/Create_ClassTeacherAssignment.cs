namespace Project_sms.Data
{
    public class Create_ClassTeacherAssignment
    {
        public int AssignmentID { get; set; }


        public int ClassId { get; set; }

        public int SectionId { get; set; }


        public int TeacherId { get; set; }


        public required string AssignedDate { get; set; }


    }
}
