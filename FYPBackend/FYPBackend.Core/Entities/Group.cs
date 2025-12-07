using System;
using System.Collections.Generic;

namespace FYPBackend.Core.Entities
{
    public class Group
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string ProjectTitle { get; set; } = string.Empty;
        public string? ProposalFilePath { get; set; }
        public int SupervisorId { get; set; }
        public string Semester { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual User Supervisor { get; set; } = null!;
        public virtual ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
        public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
        public virtual ICollection<LogbookEntry> LogbookEntries { get; set; } = new List<LogbookEntry>();
        public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
        public virtual ICollection<VivaSchedule> VivaSchedules { get; set; } = new List<VivaSchedule>(); 
        public virtual ICollection<MeetingLog> MeetingLogs { get; set; } = new List<MeetingLog>();
    }
}