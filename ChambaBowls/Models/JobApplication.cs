namespace ChambaBowls.Models
{
    public class JobApplication
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateApplied { get; set; } = DateTime.Today;
        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected

        public string ResumeFilePath { get; set; } = string.Empty;
        public string ResumeOriginalName { get; set; } = string.Empty;


        //  Foreign key to RecruitmentPost
        public int RecruitmentPostId { get; set; }
        public RecruitmentPost RecruitmentPost { get; set; }

        public bool AccountCreated { get; set; } = false;
        public DateTime? AccountCreatedOn { get; set; }



    }
}