using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using ChambaBowls.Data;
using ChambaBowls.Models;
using ChambaBowls.Services;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages
{
    public class forgot_passwordModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly EmailSender _emailSender;

        public forgot_passwordModel(ChambaBowlsContext context, EmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? Message { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Input.Email);
            if (user != null)
            {
                // 🔹 Generate secure token
                user.ResetToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
                user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);

                await _context.SaveChangesAsync();

                // 🔹 Build reset link
                var resetLink = Url.Page(
                    "/reset_password",
                    null,
                    new { email = user.Email, token = user.ResetToken },
                    Request.Scheme
                );

                // 🔹 Send email
                _emailSender.SendEmail(user.Email, "Password Reset Request",
                    $"<p>Hello,</p><p>Click <a href='{resetLink}'>here</a> to reset your password.</p>");

                Message = "If this email is registered, a reset link has been sent.";
            }
            else
            {
                // Always show generic message for security
                Message = "If this email is registered, a reset link has been sent.";
            }

            return Page();
        }

        public class InputModel
        {
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;
        }
    }
}