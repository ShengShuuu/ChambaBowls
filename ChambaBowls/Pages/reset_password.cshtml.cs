using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ChambaBowls.Pages
{
    public class reset_passwordModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public reset_passwordModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? Message { get; set; }

        public void OnGet(string email, string token)
        {
            // Pre-fill email and token from query string
            Input.Email = email;
            Input.Token = token;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            if (Input.NewPassword != Input.ConfirmPassword)
            {
                ModelState.AddModelError("Input.ConfirmPassword", "Passwords do not match.");
                return Page();
            }

            // 🔹 Find user by email
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Input.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "User not found.");
                return Page();
            }

            // 🔹 Validate token
            if (user.ResetToken != Input.Token || user.ResetTokenExpiry == null || user.ResetTokenExpiry < DateTime.UtcNow)
            {
                ModelState.AddModelError(string.Empty, "Invalid or expired token.");
                return Page();
            }

            // 🔹 Hash the new password
            user.PasswordHash = HashPassword(Input.NewPassword);

            // 🔹 Clear token after successful reset
            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            // Save changes
            await _context.SaveChangesAsync();

            Message = $"Password for {Input.Email} has been reset successfully.";
            return Page();
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public class InputModel
        {
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string Token { get; set; } = string.Empty;

            [Required, DataType(DataType.Password)]
            [StringLength(100, MinimumLength = 6)]
            public string NewPassword { get; set; } = string.Empty;

            [Required, DataType(DataType.Password)]
            [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }
    }
}