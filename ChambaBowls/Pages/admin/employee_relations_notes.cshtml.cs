using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChambaBowls.Data;
using ChambaBowls.Models;

namespace ChambaBowls.Pages.admin
{
    public class employee_relations_notesModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public employee_relations_notesModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EmployeeNote NewNote { get; set; } = new EmployeeNote();

        public async Task OnGetAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                NewNote.UserId = user.Id;
                NewNote.Email = user.Email;
                NewNote.DateFiled = DateTime.Today;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.EmployeeNotes.Add(NewNote);
            await _context.SaveChangesAsync();

            return RedirectToPage("employee_relations");
        }
    }
}