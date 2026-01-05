namespace ChambaBowls.Models
{
    public class TrainingRecord
    {
        public int Id { get; set; }
        public int TrainingId { get; set; }
        public Training Training { get; set; }

        public int UserId { get; set; }
        public UserAccount User { get; set; }

        public string Status { get; set; } = "Assigned"; // Assigned, Completed
        public DateTime? CompletionDate { get; set; }
    }
}