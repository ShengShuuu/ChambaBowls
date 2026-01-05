namespace ChambaBowls.Models
{
    public class IncidentReport
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string CaseType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Outcome { get; set; } = string.Empty;
        public string FiledBy { get; set; } = string.Empty;
        public DateTime DateFiled { get; set; }
    }
}