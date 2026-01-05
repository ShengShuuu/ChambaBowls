using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChambaBowls.Data;
using ChambaBowls.Models;

namespace ChambaBowls.Pages.admin
{
    public class employee_relations_irModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public employee_relations_irModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty]
        public IncidentReport NewIR { get; set; } = new IncidentReport();

        public async Task OnGetAsync(int id)
        {
            // Pre-fill employee info based on UserId
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                NewIR.UserId = user.Id;
                NewIR.Email = user.Email;
                NewIR.DateFiled = DateTime.Today;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.IncidentReports.Add(NewIR);
            await _context.SaveChangesAsync();

            return RedirectToPage("employee_relations");
        }
    }
}