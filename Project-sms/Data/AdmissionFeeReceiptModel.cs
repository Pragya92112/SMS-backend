namespace Project_sms.Data
{
    public class AdmissionFeeReceiptModel
    {
        public string ReceiptNo { get; set; }
        public int EnrollmentNumber { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
