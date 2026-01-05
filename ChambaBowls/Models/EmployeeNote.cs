namespace ChambaBowls.Models
{
    public class EmployeeNote
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string NoteType { get; set; } = string.Empty; // Commendation, General, Feedback
        public string Content { get; set; } = string.Empty;
        public string FiledBy { get; set; } = string.Empty;
        public DateTime DateFiled { get; set; }
    }
}