using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChambaBowls.Data;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages
{
    public class loginModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public loginModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (user == null)
            {
                ErrorMessage = "Invalid login credentials.";
                return Page();
            }

            // 🔹 Hash the entered password before comparing
            var inputHash = HashPassword(Password);

            if (user.PasswordHash != inputHash)
            {
                ErrorMessage = "Invalid login credentials.";
                return Page();
            }

            // 🔹 Build claims for cookie authentication
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.SystemRole),
                new Claim(ClaimTypes.Name, user.FullName ?? user.Email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // 🔹 Sign in with cookie authentication
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true, // keep user logged in across sessions
                    ExpiresUtc = DateTime.UtcNow.AddHours(8) // session expiry
                });

            // 🔹 Redirect based on role
            return user.SystemRole switch
            {
                "HRAdmin" => RedirectToPage("/admin/dashboard"),
                "HRStaff" => RedirectToPage("/admin/attendance"),
                "HRRecruitment" => RedirectToPage("/admin/recruitment"),
                "EmployeeManager" => RedirectToPage("/user/user_attendance"),
                "Employee" => RedirectToPage("/user/user_attendance"),
                _ => RedirectToPage("/Index")
            };
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}