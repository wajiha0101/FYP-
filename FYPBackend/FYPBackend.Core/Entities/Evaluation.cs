using System;

namespace FYPBackend.Core.Entities
{
    public class Evaluation
    {
        public int EvaluationId { get; set; }
        public int GroupId { get; set; }
        public string EvaluationType { get; set; } = string.Empty;
        public int? InternalExaminerMarks { get; set; }
        public int? ExternalExaminerMarks { get; set; }
        public int? SupervisorMarks { get; set; }
        public int? CoordinatorMarks { get; set; }
        public int? TotalMarks { get; set; }
        public string? Grade { get; set; }
        public string? Remarks { get; set; }
        public DateTime? EvaluatedAt { get; set; }
        public bool IsPublished { get; set; } = false;
        public virtual Group Group { get; set; } = null!;
    }
}