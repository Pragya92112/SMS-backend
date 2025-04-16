namespace Project_sms.Data
{
    public class MonthlyFeePaymentDto
    {
        public int EnrollmentNumber { get; set; }
        public int AcademicYearId { get; set; }
        public int ClassId { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal LateFee { get; set; }
        public decimal Discount { get; set; }
        public decimal AmountPaid { get; set; }
        public string ReceiptNo { get; set; } = string.Empty;
    }

}
