namespace FYPBackend.Core.DTOs
{
    public class CreateGroupDto
    {
        public string GroupName { get; set; } = string.Empty;
        public string ProjectTitle { get; set; } = string.Empty;
        public int SupervisorId { get; set; }
        public string Semester { get; set; } = string.Empty;
        public List<int> MemberIds { get; set; } = new List<int>();
    }

    public class GroupDetailDto
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string ProjectTitle { get; set; } = string.Empty;
        public string SupervisorName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<string> Members { get; set; } = new List<string>();
    }
}
