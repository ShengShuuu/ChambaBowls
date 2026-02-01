using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class logoutModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync()
        {
            // Clear authentication cookies
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirect to login page
            return RedirectToPage("/login");
        }
    }
}