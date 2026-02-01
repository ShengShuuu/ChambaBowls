using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChambaBowls.Pages.user
{
    [Authorize(Roles = "Employee")] // ✅ Only Employee can access
    public class user_profileModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public user_profileModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public UserAccount CurrentUser { get; set; } = new();

        public bool IsProfileComplete { get; set; }

        // ===============================
        // GET CURRENT USER ID FROM CLAIMS
        // ===============================
        private int CurrentUserId
        {
            get
            {
                // ⚠️ Use ClaimsPrincipal from PageModel.User
                var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        // ===============================
        // ON GET
        // ===============================
        public async Task<IActionResult> OnGetAsync()
        {
            CurrentUser = await _context.Users.FindAsync(CurrentUserId) ?? new UserAccount();

            // Check if profile has essential fields for attendance
            IsProfileComplete = !string.IsNullOrEmpty(CurrentUser.FullName)
                && !string.IsNullOrEmpty(CurrentUser.PhoneNumber)
                && !string.IsNullOrEmpty(CurrentUser.Address)
                && !string.IsNullOrEmpty(CurrentUser.JobTitle);

            return Page();
        }

        // ===============================
        // UPDATE PERSONAL DETAILS
        // ===============================
        public async Task<IActionResult> OnPostUpdateDetailsAsync(string JobTitle, string PhoneNumber, string Address)
        {
            var user = await _context.Users.FindAsync(CurrentUserId);
            if (user != null)
            {
                user.JobTitle = JobTitle;
                user.PhoneNumber = PhoneNumber;
                user.Address = Address;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("user_profile");
        }

        // ===============================
        // CHANGE PASSWORD
        // ===============================
        public async Task<IActionResult> OnPostChangePasswordAsync(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            var user = await _context.Users.FindAsync(CurrentUserId);
            if (user != null)
            {
                var passwordHasher = new PasswordHasher<UserAccount>();
                var verify = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, CurrentPassword);

                if (verify == PasswordVerificationResult.Success && NewPassword == ConfirmPassword)
                {
                    user.PasswordHash = passwordHasher.HashPassword(user, NewPassword);
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToPage("user_profile");
        }

        // ===============================
        // REQUEST RESET (OPTIONAL)
        // ===============================
        public async Task<IActionResult> OnPostRequestResetAsync()
        {
            var user = await _context.Users.FindAsync(CurrentUserId);
            if (user != null)
            {
                // TODO: Implement email sending logic
                Console.WriteLine($"Reset instructions sent to {user.Email}");
            }
            return RedirectToPage("user_profile");
        }
    }
}