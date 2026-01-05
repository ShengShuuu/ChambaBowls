using System;

namespace ChambaBowls.Models
{
    public class RecruitmentHistory
    {
        public int Id { get; set; }

        //  Links to recruitment post or application
        public int? RecruitmentPostId { get; set; }
        public RecruitmentPost? RecruitmentPost { get; set; }

        public int? JobApplicationId { get; set; }
        public JobApplication? JobApplication { get; set; }

        //  Action details
        public string Action { get; set; } = string.Empty;

        //  Category for quick filters
        // Examples: "PostClosed", "AccountCreated", "StatusUpdate"
        public string Category { get; set; } = string.Empty;

        //  Who performed the action
        public string? PerformedBy { get; set; }

        // ⏱️ When it happened
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}