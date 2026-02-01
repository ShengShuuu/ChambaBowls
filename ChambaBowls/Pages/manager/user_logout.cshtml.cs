using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ChambaBowls.Pages.manager
{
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