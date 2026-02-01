using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages.manager
{
    public class user_profileModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public user_profileModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public UserAccount User { get; set; } = new();

        // Simulated user ID (replace with actual auth logic)
        public int CurrentUserId => 4; // employee@chamba.com

        public async Task OnGetAsync()
        {
            User = await _context.Users.FindAsync(CurrentUserId) ?? new UserAccount();
        }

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

        public async Task<IActionResult> OnPostChangePasswordAsync(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            var user = await _context.Users.FindAsync(CurrentUserId);
            if (user != null && user.PasswordHash == CurrentPassword && NewPassword == ConfirmPassword)
            {
                user.PasswordHash = NewPassword; // ⚠️ In production, hash properly
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("user_profile");
        }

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