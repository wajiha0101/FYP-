using System;

namespace FYPBackend.Core.Entities
{
    public class VivaSchedule
    {
        public int VivaId { get; set; }
        public int GroupId { get; set; }
        public DateTime ScheduledDateTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public string VivaType { get; set; } = string.Empty;
        public string? PanelMembers { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual Group Group { get; set; } = null!;
    }
}