using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")] // ✅ Only Admins can access this page
    public class employee_relations_irModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public employee_relations_irModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty]
        public IncidentReport NewIR { get; set; } = new IncidentReport();

        // Dropdown list of employees
        public List<SelectListItem> EmployeeEmails { get; set; } = new List<SelectListItem>();

        public async Task OnGetAsync(int? id)
        {
            // Load all employees for dropdown
            EmployeeEmails = await _context.Users
                .Select(u => new SelectListItem
                {
                    Value = u.Email,
                    Text = u.Email
                })
                .ToListAsync();

            if (id.HasValue)
            {
                var user = await _context.Users.FindAsync(id.Value);
                if (user != null)
                {
                    NewIR.UserId = user.Id;
                    NewIR.Email = user.Email; // Pre-select in dropdown
                }
            }

            // Set default date to today
            if (NewIR.DateFiled == default)
            {
                NewIR.DateFiled = DateTime.Today;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.IncidentReports.Add(NewIR);
            await _context.SaveChangesAsync();

            return RedirectToPage("employee_relations");
        }
    }
}