namespace FYPBackend.Core.DTOs
{
    public class CreateEvaluationDto
    {
        public int GroupId { get; set; }
        public string EvaluationType { get; set; } = string.Empty; // "Proposal", "Midterm", "Final"
        public int? InternalExaminerMarks { get; set; }
        public int? ExternalExaminerMarks { get; set; }
        public int? SupervisorMarks { get; set; }
        public int? CoordinatorMarks { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }

    public class EvaluationDetailDto
    {
        public int EvaluationId { get; set; }
        public string EvaluationType { get; set; } = string.Empty;
        public int? TotalMarks { get; set; }
        public string Grade { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
    }
}
