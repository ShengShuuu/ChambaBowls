using System;
using System.ComponentModel.DataAnnotations;

namespace ChambaBowls.Models
{
    public class AttendanceLog
    {
        public int Id { get; set; }

        // Link to the employee/user
        [Required]
        public int UserId { get; set; }

        public UserAccount? User { get; set; }  // navigation property

        // Attendance details
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Present"; // Present, Late, Absent

        // Time in/out
        [DataType(DataType.Time)]
        public TimeSpan? TimeIn { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan? TimeOut { get; set; }
    }
}