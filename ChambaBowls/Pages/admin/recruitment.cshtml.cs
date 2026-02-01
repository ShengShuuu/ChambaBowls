using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class recruitmentModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public recruitmentModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<RecruitmentPost> RecruitmentPosts { get; set; } = new();

        public async Task OnGetAsync()
        {
            RecruitmentPosts = await _context.RecruitmentPosts
                .Include(r => r.Applications)
                .OrderByDescending(r => r.DatePosted)
                .ToListAsync();

            // 🔹 Filter out applicants who already have accounts created
            foreach (var post in RecruitmentPosts)
            {
                post.Applications = post.Applications
                    .Where(a => !a.AccountCreated)
                    .ToList();
            }
        }

        public async Task<IActionResult> OnPostCloseAsync(int id)
        {
            var post = await _context.RecruitmentPosts.FindAsync(id);
            if (post != null)
            {
                post.Status = "Closed";

                _context.RecruitmentHistories.Add(new RecruitmentHistory
                {
                    RecruitmentPostId = post.Id,
                    Action = $"Closed job post '{post.JobTitle}'",
                    Category = "PostClosed",
                    PerformedBy = User.Identity?.Name ?? "System",
                    Timestamp = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostOpenAsync(int id)
        {
            var post = await _context.RecruitmentPosts.FindAsync(id);
            if (post != null)
            {
                post.Status = "Open";

                _context.RecruitmentHistories.Add(new RecruitmentHistory
                {
                    RecruitmentPostId = post.Id,
                    Action = $"Reopened job post '{post.JobTitle}'",
                    Category = "PostOpened",
                    PerformedBy = User.Identity?.Name ?? "System",
                    Timestamp = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // Mark Pending → ForInterview
        public async Task<IActionResult> OnPostMarkForInterviewAsync(int id)
        {
            var app = await _context.JobApplications
                .Include(a => a.RecruitmentPost)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (app == null || app.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Applicant not found or not pending.";
                return RedirectToPage();
            }

            app.Status = "ForInterview";

            _context.RecruitmentHistories.Add(new RecruitmentHistory
            {
                JobApplicationId = app.Id,
                RecruitmentPostId = app.RecruitmentPostId,
                Action = $"Applicant '{app.FullName}' moved to ForInterview",
                Category = "StatusUpdate",
                PerformedBy = User.Identity?.Name ?? "System",
                Timestamp = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return RedirectToPage("/admin/recruitment_forinterview");
        }

        // Creates a UserAccount from a Hired application
        public async Task<IActionResult> OnPostCreateEmployeeAsync(int id)
        {
            var app = await _context.JobApplications
                .Include(a => a.RecruitmentPost)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (app == null)
                return NotFound();

            if (app.Status != "Hired")
            {
                TempData["ErrorMessage"] = "Account creation is only available for 'Hired' applicants.";
                return RedirectToPage();
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == app.Email);
            if (existingUser != null)
            {
                TempData["ErrorMessage"] = "An account with this email already exists.";
                return RedirectToPage();
            }

            var newUser = new UserAccount
            {
                Email = app.Email,
                JobTitle = app.RecruitmentPost?.JobTitle ?? "Employee",
                SystemRole = "Employee",
                PasswordHash = "changeme123" // NOTE: replace with secure password handling
            };

            _context.Users.Add(newUser);

            // 🔹 Mark applicant as account created
            app.AccountCreated = true;
            app.AccountCreatedOn = DateTime.UtcNow;

            _context.RecruitmentHistories.Add(new RecruitmentHistory
            {
                JobApplicationId = app.Id,
                RecruitmentPostId = app.RecruitmentPostId,
                Action = $"Created account for '{app.FullName}'",
                Category = "AccountCreated",
                PerformedBy = User.Identity?.Name ?? "System",
                Timestamp = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Account created for {app.FullName}.";
            return RedirectToPage();
        }
    }
}
