using System;

namespace FYPBackend.Core.Entities
{
    public class Submission
    {
        public int SubmissionId { get; set; }
        
        public int GroupId { get; set; }
        
        public int AssignmentId { get; set; }
        
        public int StudentId { get; set; } // Student who submitted
        
        public string FilePath { get; set; } = string.Empty;
        
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        
        public string Status { get; set; } = "Pending"; // Pending, Reviewed, Graded
        
        public int? Marks { get; set; }
        
        public string? Remarks { get; set; }

        // Navigation Properties
        public virtual Group Group { get; set; } = null!;
        
        public virtual Assignment Assignment { get; set; } = null!;
        
        public virtual User Student { get; set; } = null!;
    }
}