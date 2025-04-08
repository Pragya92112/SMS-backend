namespace Project_sms.Data
{
    public class FeeLedger
    {
        public int FeeId { get; set; }
        public int EnrollmentNumber { get; set; }
        public int AcademicYearId { get; set; }
        public int ClassId { get; set; }
        public string MonthName { get; set; }
        public int Year { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal LateFee { get; set; }
        public decimal Discount { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string ReceiptNo { get; set; }
        public bool IsAdmissionFee { get; set; }
    }
}
