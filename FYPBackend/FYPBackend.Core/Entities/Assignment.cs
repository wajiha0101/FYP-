using System;
using System.Collections.Generic;

namespace FYPBackend.Core.Entities
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        
        public string Title { get; set; } = string.Empty; // Proposal, SRS, PPD, Initial Defense, etc.
        
        public string Description { get; set; } = string.Empty;
        
        public DateTime Deadline { get; set; }
        
        public int TotalMarks { get; set; }
        
        public string? QuestionFilePath { get; set; }
        
        public int CreatedBy { get; set; } // Admin/Coordinator UserId
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}