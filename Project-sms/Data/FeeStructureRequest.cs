using System.ComponentModel.DataAnnotations;

namespace Project_sms.Data
{
    public class FeeStructureRequest
    {
        public int SectionId { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal OtherCharges { get; set; }
    }
}
