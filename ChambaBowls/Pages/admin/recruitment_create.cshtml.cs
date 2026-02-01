using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;


namespace ChambaBowls.Pages.admin
{

    [Authorize(Roles = "Admin")]
    public class recruitment_createModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public recruitment_createModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required]
            [Display(Name = "Job Title")]
            public string JobTitle { get; set; } = string.Empty;

            [Required]
            [Display(Name = "General Description")]
            public string Description { get; set; } = string.Empty;

            [Display(Name = "Responsibilities")]
            public string Responsibilities { get; set; } = string.Empty;

            [Display(Name = "Qualifications")]
            public string Qualifications { get; set; } = string.Empty;

            [Display(Name = "Benefits")]
            public string Benefits { get; set; } = string.Empty;
        }

        public void OnGet()
        {
            // Just render the form
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var post = new RecruitmentPost
            {
                JobTitle = Input.JobTitle,
                Description = Input.Description,
                Responsibilities = Input.Responsibilities,
                Qualifications = Input.Qualifications,
                Benefits = Input.Benefits,
                Status = "Open",
                DatePosted = DateTime.UtcNow
            };

            _context.RecruitmentPosts.Add(post);
            await _context.SaveChangesAsync();

            // 🔹 Log history for audit trail
            _context.RecruitmentHistories.Add(new RecruitmentHistory
            {
                RecruitmentPostId = post.Id,
                Action = $"Created recruitment post '{post.JobTitle}'",
                Category = "PostCreated",
                PerformedBy = User.Identity?.Name,
                Timestamp = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Recruitment post '{Input.JobTitle}' created successfully.";
            return RedirectToPage("/admin/recruitment");
        }
    }
}