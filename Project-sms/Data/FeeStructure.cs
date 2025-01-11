namespace Project_sms.Data
{
    public class FeeStructure
    {
        public int FeeStructureId { get; set; }
        public int SectionId { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal TotalFee { get; set; } // Computed column
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
