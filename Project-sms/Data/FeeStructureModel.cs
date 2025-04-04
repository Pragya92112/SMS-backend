namespace Project_sms.Data
{
    public class FeeStructureModel
    {
        public int FeeStructureId { get; set; }
        public int ClassID { get; set; }
        public int AcademicYear { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal AdmissionFee { get; set; }
        public decimal? LateFee { get; set; }
    }
}
