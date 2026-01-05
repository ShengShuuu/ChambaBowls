namespace ChambaBowls.Models
{
    public class RecruitmentPost
    {
        public int Id { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Responsibilities { get; set; } = string.Empty;
        public string Qualifications { get; set; } = string.Empty;
        public string Benefits { get; set; } = string.Empty;

        public DateTime DatePosted { get; set; } = DateTime.Today;
        public string Status { get; set; } = "Open"; // Open, Closed

        // ✅ Navigation property: one post can have many applications
        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}