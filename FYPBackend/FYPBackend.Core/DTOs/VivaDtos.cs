namespace FYPBackend.Core.DTOs
{
    public class CreateVivaScheduleDto
    {
        public int GroupId { get; set; }
        public string VivaType { get; set; } = string.Empty; // "Proposal", "Final"
        public DateTime ScheduledDateTime { get; set; }
        public string Location { get; set; } = string.Empty;
    }

    public class VivaScheduleDetailDto
    {
        public int VivaId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string VivaType { get; set; } = string.Empty;
        public DateTime ScheduledDateTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
