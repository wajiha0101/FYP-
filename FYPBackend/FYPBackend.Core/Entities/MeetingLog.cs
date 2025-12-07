using System;

namespace FYPBackend.Core.Entities
{
    public class MeetingLog
    {
        public int MeetingId { get; set; }
        public int GroupId { get; set; }
        public int SupervisorId { get; set; }
        public DateTime MeetingDate { get; set; }
        public string Minutes { get; set; } = string.Empty;
        public string? NextMeetingPlan { get; set; }
        public string? AttendedMembers { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual Group Group { get; set; } = null!;
        public virtual User Supervisor { get; set; } = null!;
    }
}