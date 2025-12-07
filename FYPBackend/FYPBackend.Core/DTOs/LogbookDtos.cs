namespace FYPBackend.Core.DTOs
{
    public class CreateLogbookEntryDto
    {
        public int WeekNumber { get; set; }
        public string Progress { get; set; } = string.Empty;
        public string NextMeetingPlan { get; set; } = string.Empty;
        public DateTime MeetingDate { get; set; }
    }

    public class LogbookEntryDetailDto
    {
        public int LogbookId { get; set; }
        public int WeekNumber { get; set; }
        public string Progress { get; set; } = string.Empty;
        public string NextMeetingPlan { get; set; } = string.Empty;
        public string SupervisorComments { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime MeetingDate { get; set; }
    }

    public class SignLogbookEntryDto
    {
        public int LogbookId { get; set; }
        public string Comments { get; set; } = string.Empty;
        public bool Approved { get; set; }
    }
}
