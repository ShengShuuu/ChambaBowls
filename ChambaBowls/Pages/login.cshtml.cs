using ChambaBowls.Data;
using ChambaBowls.Models;
using ChambaBowls.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChambaBowls.Pages
{
    public class loginModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly PasswordHasher<UserAccount> _passwordHasher;
        private readonly EmailSender _emailSender;

        public loginModel(ChambaBowlsContext context, EmailSender emailSender)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<UserAccount>();
            _emailSender = emailSender;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Email and password are required.";
                return Page();
            }

            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);

                if (user == null)
                {
                    ErrorMessage = "Invalid email or password.";
                    return Page();
                }

                // 🔒 Check if user is temporarily locked
                if (user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow)
                {
                    ErrorMessage = $"Account locked. Try again at {user.LockoutEnd.Value.ToLocalTime():HH:mm}";
                    return Page();
                }

                // 🔐 Verify password
                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, Password);

                if (result != PasswordVerificationResult.Success)
                {
                    // Increment failed attempts
                    user.FailedLoginAttempts++;

                    if (user.FailedLoginAttempts >= 3)
                    {
                        user.LockoutEnd = DateTime.UtcNow.AddMinutes(5); // lock 5 mins
                        user.FailedLoginAttempts = 0;
                    }

                    await _context.SaveChangesAsync();

                    ErrorMessage = "Invalid email or password.";
                    return Page();
                }

                // Reset failed attempts and lockout
                user.FailedLoginAttempts = 0;
                user.LockoutEnd = null;
                await _context.SaveChangesAsync();

                // ===============================
                // 2FA CODE GENERATION & TIMER
                // ===============================
                if (user.TwoFactorCode == null || user.TwoFactorExpiry < DateTime.UtcNow)
                {
                    var code = new Random().Next(100000, 999999).ToString();
                    user.TwoFactorCode = code;
                    user.TwoFactorExpiry = DateTime.UtcNow.AddMinutes(5);
                    user.TwoFactorResendAvailableAt = DateTime.UtcNow.AddMinutes(2);

                    await _context.SaveChangesAsync();

                    await _emailSender.SendEmailAsync(
                        user.Email,
                        "Your Login Verification Code",
                        $"<p>Hello {user.FullName ?? user.Email},</p>" +
                        $"<p>Your verification code is: <strong>{code}</strong></p>" +
                        "<p>It expires in 5 minutes.</p>"
                    );
                }

                // ===============================
                // Keep original redirection to VerifyCode
                // ===============================
                return RedirectToPage("/VerifyCode", new { email = user.Email });
            }
            catch
            {
                ErrorMessage = "An error occurred during login.";
                return Page();
            }
        }

        // ===============================
        // New method to sign in user after successful 2FA
        // Call this from VerifyCode page
        // ===============================
        public async Task SignInUserAsync(UserAccount user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName ?? user.Email),
                new Claim(ClaimTypes.Role, user.SystemRole)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddHours(8)
                });
        }
    }
}