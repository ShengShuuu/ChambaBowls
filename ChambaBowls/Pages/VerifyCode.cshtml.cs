using ChambaBowls.Data;
using ChambaBowls.Models;
using ChambaBowls.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChambaBowls.Pages
{
    public class VerifyCodeModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly EmailSender _emailSender;

        public VerifyCodeModel(ChambaBowlsContext context, EmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        [BindProperty]
        public string Code { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Email { get; set; }

        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }
        public DateTime? ResendAvailableAt { get; set; }

        // ===============================
        // GET
        // ===============================
        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(Email))
                return RedirectToPage("/Login");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (user == null)
                return RedirectToPage("/Login");

            ResendAvailableAt = user.TwoFactorResendAvailableAt;
            return Page();
        }

        // ===============================
        // VERIFY CODE
        // ===============================
        public async Task<IActionResult> OnPostVerifyAsync()
        {
            if (string.IsNullOrEmpty(Email))
                return RedirectToPage("/Login");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (user == null)
                return RedirectToPage("/Login");

            if (user.TwoFactorCode != Code ||
                user.TwoFactorExpiry == null ||
                user.TwoFactorExpiry < DateTime.UtcNow)
            {
                ErrorMessage = "Invalid or expired code.";
                ResendAvailableAt = user.TwoFactorResendAvailableAt;
                return Page();
            }

            // Clear 2FA fields after successful verification
            user.TwoFactorCode = null;
            user.TwoFactorExpiry = null;
            user.TwoFactorResendAvailableAt = null;
            await _context.SaveChangesAsync();

            // ===============================
            // SIGN IN USER WITH COOKIE + CLAIMS
            // ===============================
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // dynamic CurrentUserId
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName ?? user.Email),
                new Claim(ClaimTypes.Role, user.SystemRole)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddHours(8)
                });

            // ===============================
            // ROLE-BASED REDIRECTION
            // ===============================
            return user.SystemRole switch
            {
                "HRAdmin" => RedirectToPage("/admin/dashboard"),
                "HRStaff" => RedirectToPage("/admin/attendance"),
                "HrRecruitment" => RedirectToPage("/HrRecruitment/recruitment"),
                "EmployeeManager" => RedirectToPage("/user/user_attendance"),
                "Employee" => RedirectToPage("/user/user_attendance"),
                "Admin" => RedirectToPage("/admin/dashboard"),
                _ => RedirectToPage("/Index")
            };
        }

        // ===============================
        // RESEND CODE
        // ===============================
        public async Task<IActionResult> OnPostResendAsync()
        {
            if (string.IsNullOrEmpty(Email))
                return RedirectToPage("/Login");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (user == null)
                return RedirectToPage("/Login");

            // 🔒 Prevent refresh bypass
            if (user.TwoFactorResendAvailableAt.HasValue && user.TwoFactorResendAvailableAt > DateTime.UtcNow)
            {
                ErrorMessage = "Please wait before requesting another code.";
                ResendAvailableAt = user.TwoFactorResendAvailableAt;
                return Page();
            }

            // ===============================
            // 2FA CODE GENERATION & TIMER
            // ===============================
            var code = new Random().Next(100000, 999999).ToString();
            user.TwoFactorCode = code;
            user.TwoFactorExpiry = DateTime.UtcNow.AddMinutes(5);

            // ⏳ 2-minute cooldown for resend
            user.TwoFactorResendAvailableAt = DateTime.UtcNow.AddMinutes(2);

            await _context.SaveChangesAsync();

            // Send verification code via email
            await _emailSender.SendEmailAsync(
                user.Email,
                "Your Login Verification Code",
                $"<p>Hello {user.FullName ?? user.Email},</p>" +
                $"<p>Your verification code is: <strong>{code}</strong></p>" +
                "<p>It expires in 5 minutes.</p>"
            );

            SuccessMessage = "A new verification code has been sent.";
            ResendAvailableAt = user.TwoFactorResendAvailableAt;

            return Page();
        }
    }
}