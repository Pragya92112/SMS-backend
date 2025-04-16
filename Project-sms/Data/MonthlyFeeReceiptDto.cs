namespace Project_sms.Data
{
    public class MonthlyFeeReceiptDto
    {
        public FeeLedger CurrentPayment { get; set; }
        public FeeLedger? PreviousPayment { get; set; }
    }

}
