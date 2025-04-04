namespace Project_sms.Data
{
    public class StudentFees
    {
        public int FeeStructureId { get; set; }
        public string Class { get; set; }
        public int SectionId { get; set; }
        public int AcademicYear { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal AdmissionFee { get; set; }
        public decimal? LateFee { get; set; }
    }
}
