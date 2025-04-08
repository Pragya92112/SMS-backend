namespace Project_sms.Data
{
    public class FeeStructure
    {
        public int FeeStructureId { get; set; }
        public int ClassId { get; set; }
        public int AcademicYearId { get; set; }
        public decimal AdmissionFee { get; set; }
        public decimal MonthlyFeeAmount { get; set; }
        public decimal LateFeePerMonth { get; set; }
        public decimal DiscountAllowed { get; set; }
    }
}
