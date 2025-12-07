namespace FYPBackend.Core.Entities
{
    public class GroupMember
    {
        public int GroupMemberId { get; set; }
        
        public int GroupId { get; set; }
        
        public int StudentId { get; set; }

        public string Role { get; set; } = "Member"; // Leader, Member
        
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Group Group { get; set; } = null!;
        
        public virtual User Student { get; set; } = null!;
    }
}