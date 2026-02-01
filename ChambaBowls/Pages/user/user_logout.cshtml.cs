using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.user
{
    [Authorize] // ✅ Only logged-in users can access logout
    public class user_logoutModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync()
        {
            // Clear authentication cookies/session
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirect back to login page
            return RedirectToPage("/login");
        }
    }
}