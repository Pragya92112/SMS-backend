namespace Project_sms.Data
{
    public class TimeTableRequest
    {
        public int SectionId { get; set; }
        public List<TimeTableEntry> TimeTableEntries { get; set; }
    }
}
