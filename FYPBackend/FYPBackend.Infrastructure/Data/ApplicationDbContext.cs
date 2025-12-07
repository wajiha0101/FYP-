using Microsoft.EntityFrameworkCore;
using FYPBackend.Core.Entities;

namespace FYPBackend.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<LogbookEntry> LogbookEntries { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<VivaSchedule> VivaSchedules { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<MeetingLog> MeetingLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Group Configuration
            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(e => e.GroupId);
                entity.Property(e => e.GroupName).IsRequired().HasMaxLength(100);
                entity.HasOne(e => e.Supervisor)
                      .WithMany(u => u.SupervisedGroups)
                      .HasForeignKey(e => e.SupervisorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // GroupMember Configuration
            modelBuilder.Entity<GroupMember>(entity =>
            {
                entity.HasKey(e => e.GroupMemberId);
                entity.HasOne(e => e.Group)
                      .WithMany(g => g.Members)
                      .HasForeignKey(e => e.GroupId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Student)
                      .WithMany(u => u.GroupMemberships)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Submission Configuration
            modelBuilder.Entity<Submission>(entity =>
            {
                entity.HasKey(e => e.SubmissionId);
                entity.HasOne(e => e.Group)
                      .WithMany(g => g.Submissions)
                      .HasForeignKey(e => e.GroupId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Student)
                      .WithMany(u => u.Submissions)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // LogbookEntry Configuration
            modelBuilder.Entity<LogbookEntry>(entity =>
            {
                entity.HasKey(e => e.LogbookId);
                entity.HasOne(e => e.Group)
                      .WithMany(g => g.LogbookEntries)
                      .HasForeignKey(e => e.GroupId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Student)
                      .WithMany(u => u.LogbookEntries)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Evaluation Configuration
            modelBuilder.Entity<Evaluation>(entity =>
            {
                entity.HasKey(e => e.EvaluationId);
                entity.HasOne(e => e.Group)
                      .WithMany(g => g.Evaluations)
                      .HasForeignKey(e => e.GroupId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // VivaSchedule Configuration
            modelBuilder.Entity<VivaSchedule>(entity =>
            {
                entity.HasKey(e => e.VivaId);
                entity.HasOne(e => e.Group)
                      .WithMany(g => g.VivaSchedules)
                      .HasForeignKey(e => e.GroupId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // MeetingLog Configuration
            modelBuilder.Entity<MeetingLog>(entity =>
            {
                entity.HasKey(e => e.MeetingId);
                entity.HasOne(e => e.Group)
                      .WithMany(g => g.MeetingLogs)
                      .HasForeignKey(e => e.GroupId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Supervisor)
                      .WithMany()
                      .HasForeignKey(e => e.SupervisorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed Data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Default Admin User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Email = "admin@fyp.com",
                    FullName = "System Administrator",
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    UserId = 2,
                    Username = "supervisor1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("super123"),
                    Email = "supervisor@fyp.com",
                    FullName = "Dr. Ahmed Khan",
                    Role = "Supervisor",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    UserId = 3,
                    Username = "student1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("stud123"),
                    Email = "student1@fyp.com",
                    FullName = "Ali Hassan",
                    Role = "Student",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );
        }
    }
}