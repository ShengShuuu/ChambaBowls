using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class employee_relations_notesModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public employee_relations_notesModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EmployeeNote NewNote { get; set; } = new EmployeeNote();

        // Dropdown list of employees
        public List<SelectListItem> EmployeeEmails { get; set; } = new List<SelectListItem>();

        public async Task OnGetAsync(int? id)
        {
            // Load all employees for dropdown with full name
            EmployeeEmails = await _context.Users
                .Select(u => new SelectListItem
                {
                    Value = u.Email,
                    Text = u.FullName ?? u.Email // Show full name or email as fallback
                })
                .ToListAsync();

            if (id.HasValue)
            {
                var user = await _context.Users.FindAsync(id.Value);
                if (user != null)
                {
                    NewNote.UserId = user.Id;
                    NewNote.Email = user.Email;
                    NewNote.FullName = user.FullName ?? user.Email; // Set full name
                }
            }

            // Set default date to today
            if (NewNote.DateFiled == default)
            {
                NewNote.DateFiled = DateTime.Today;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                // Get the selected user to populate FullName if not already set
                if (!string.IsNullOrEmpty(NewNote.Email) && string.IsNullOrEmpty(NewNote.FullName))
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == NewNote.Email);
                    if (user != null)
                    {
                        NewNote.FullName = user.FullName ?? user.Email;
                        NewNote.UserId = user.Id;
                    }
                }

                // Set FiledByName if not already set
                if (string.IsNullOrEmpty(NewNote.FiledByName) && !string.IsNullOrEmpty(NewNote.FiledBy))
                {
                    var filedByUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == NewNote.FiledBy);
                    if (filedByUser != null)
                    {
                        NewNote.FiledByName = filedByUser.FullName ?? filedByUser.Email;
                    }
                }

                _context.EmployeeNotes.Add(NewNote);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Employee note has been created successfully!";
                return RedirectToPage("employee_relations");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error creating note: " + ex.Message);
                return Page();
            }
        }
    }
}