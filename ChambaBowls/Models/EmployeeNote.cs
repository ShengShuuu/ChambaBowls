namespace ChambaBowls.Models
{
    public class EmployeeNote
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty; // Add this
        public string NoteType { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string FiledBy { get; set; } = string.Empty;
        public string FiledByName { get; set; } = string.Empty; // Add this
        public DateTime DateFiled { get; set; }
    }
}