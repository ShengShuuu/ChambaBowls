using ChambaBowls.Models;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Data
{
    public class ChambaBowlsContext : DbContext
    {
        public ChambaBowlsContext(DbContextOptions<ChambaBowlsContext> options)
            : base(options) { }

       
        public DbSet<UserAccount> Users { get; set; }
        public DbSet<AttendanceLog> AttendanceLogs { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<Training> Trainings { get; set; }
        public DbSet<TrainingRecord> TrainingRecords { get; set; }
        public DbSet<IncidentReport> IncidentReports { get; set; }
        public DbSet<EmployeeNote> EmployeeNotes { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
        public DbSet<Announcement> Announcements { get; set; }






        //  Recruitment DbSets
        public DbSet<RecruitmentPost> RecruitmentPosts { get; set; }
        public DbSet<RecruitmentHistory> RecruitmentHistories { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 RecruitmentPost → JobApplications
            modelBuilder.Entity<JobApplication>()
                .HasOne(j => j.RecruitmentPost)
                .WithMany(r => r.Applications)
                .HasForeignKey(j => j.RecruitmentPostId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 Training → TrainingRecords
            modelBuilder.Entity<TrainingRecord>()
                .HasOne(r => r.Training)
                .WithMany(t => t.Records)
                .HasForeignKey(r => r.TrainingId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 UserAccount → AttendanceLogs
            modelBuilder.Entity<AttendanceLog>()
                .HasOne(a => a.User)
                .WithMany(u => u.AttendanceLogs)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);




            // Seed Users
            modelBuilder.Entity<UserAccount>().HasData(
                new UserAccount
                {
                    Id = -1,
                    Email = "robinsontan.529@gmail.com",
                    PasswordHash = "admin123",
                    SystemRole = "HRAdmin",
                    JobTitle = "Manager"
                }
            );





            //  Seed Recruitment Posts
            modelBuilder.Entity<RecruitmentPost>().HasData(
                new RecruitmentPost { Id = 1, JobTitle = "Kitchen Staff", Description = "Assist in food preparation and kitchen operations.", DatePosted = new DateTime(2025, 12, 1), Status = "Open" },
                new RecruitmentPost { Id = 2, JobTitle = "HR Assistant", Description = "Support HR operations including recruitment and payroll.", DatePosted = new DateTime(2025, 12, 1), Status = "Open" }
            );
        }
    }
}