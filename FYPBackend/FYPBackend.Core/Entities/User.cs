using System;
using System.Collections.Generic;

namespace FYPBackend.Core.Entities
{
    public class User
    {
        public int UserId { get; set; }
        
        public string Username { get; set; } = string.Empty;
        
        public string PasswordHash { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;
        
        public string FullName { get; set; } = string.Empty;
        
        public string Role { get; set; } = string.Empty; // Student, Supervisor, Admin, SysAdmin
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
        
        public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
        
        public virtual ICollection<LogbookEntry> LogbookEntries { get; set; } = new List<LogbookEntry>();
        
        public virtual ICollection<Group> SupervisedGroups { get; set; } = new List<Group>();
    }
}