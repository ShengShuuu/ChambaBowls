using System;
using System.ComponentModel.DataAnnotations;

namespace ChambaBowls.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }

        //  Foreign key to UserAccount
        [Required]
        public int UserId { get; set; }
        public UserAccount User { get; set; }

        //  Leave details
        [Required]
        [StringLength(50)]
        public string LeaveType { get; set; } = string.Empty; // e.g. Sick, Vacation, Emergency

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        //  Status managed by HR
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        // 📌 Optional reason field
        [StringLength(250)]
        public string Reason { get; set; } = string.Empty;

        // 📌 Date submitted
        public DateTime DateSubmitted { get; set; } = DateTime.Now;
    }
}