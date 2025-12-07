using System;

namespace FYPBackend.Core.Entities
{
    public class LogbookEntry
    {
        public int LogbookId { get; set; }
        
        public int GroupId { get; set; }
        
        public int StudentId { get; set; }
        
        public DateTime MeetingDate { get; set; }
        
        public int WeekNumber { get; set; } // 1-24 (12 in 7th semester, 12 in 8th semester)
        
        public string Progress { get; set; } = string.Empty;
        
        public string? SupervisorComments { get; set; }
        
        public string? NextMeetingPlan { get; set; }
        
        public string? SignatureFilePath { get; set; }
        
        public string Status { get; set; } = "Pending"; // Pending, Approved
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Group Group { get; set; } = null!;
        
        public virtual User Student { get; set; } = null!;
    }
}