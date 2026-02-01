using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChambaBowls.Models
{
    [Table("Users")]
    public class UserAccount
    {
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }

        [Required]
        public string SystemRole { get; set; } = "Employee";

        [Required]
        public string JobTitle { get; set; } = string.Empty;

        // Personal Information
        public string? FullName { get; set; }
        public int? Age { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? CivilStatus { get; set; }
        public string? Nationality { get; set; }
        public string? Religion { get; set; }

        // Contact Information
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? CurrentAddress { get; set; }
        public string? PermanentAddress { get; set; }

        // Emergency Contact
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactNumber { get; set; }
        public string? EmergencyContactRelationship { get; set; }

        // Statutory Numbers
        public string? SSSNumber { get; set; }
        public string? PhilHealthNumber { get; set; }
        public string? PagIbigNumber { get; set; }
        public string? TINNumber { get; set; }

        // Work Experience
        public string? CompanyName { get; set; }
        public string? Position { get; set; }
        public DateTime? WorkStartDate { get; set; }
        public DateTime? WorkEndDate { get; set; }
        public string? ReasonForLeaving { get; set; }

        // Family Information
        public string? FathersName { get; set; }
        public string? MothersName { get; set; }
        public string? SpousesName { get; set; }
        public int? NumberOfChildren { get; set; }
        public string? Dependents { get; set; }

        // Health Information
        public string? BloodType { get; set; }
        public string? KnownAllergies { get; set; }
        public string? PreExistingConditions { get; set; }
        public string? VaccinationStatus { get; set; }

        // Security 
        public int FailedLoginAttempts { get; set; } = 0;
        public DateTime? LockoutEnd { get; set; }
        public bool IsTwoFactorEnabled { get; set; } = true;
        public string? TwoFactorCode { get; set; }
        public DateTime? TwoFactorExpiry { get; set; }

        public DateTime? TwoFactorResendAvailableAt { get; set; }



        // Navigation property
        public ICollection<AttendanceLog> AttendanceLogs { get; set; } = new List<AttendanceLog>();
    }
}
