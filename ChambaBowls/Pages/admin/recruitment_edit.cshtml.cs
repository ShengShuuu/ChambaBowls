using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class recruitment_editModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public recruitment_editModel(ChambaBowlsContext context)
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

        public int PostId { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var post = await _context.RecruitmentPosts.FindAsync(id);
            if (post == null)
                return NotFound();

            PostId = post.Id;
            Input = new InputModel
            {
                JobTitle = post.JobTitle,
                Description = post.Description,
                Responsibilities = post.Responsibilities,
                Qualifications = post.Qualifications,
                Benefits = post.Benefits
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
                return Page();

            var post = await _context.RecruitmentPosts.FindAsync(id);
            if (post == null)
                return NotFound();

            post.JobTitle = Input.JobTitle;
            post.Description = Input.Description;
            post.Responsibilities = Input.Responsibilities;
            post.Qualifications = Input.Qualifications;
            post.Benefits = Input.Benefits;

            // 🔹 Log history
            _context.RecruitmentHistories.Add(new RecruitmentHistory
            {
                RecruitmentPostId = post.Id,
                Action = $"Edited job post '{post.JobTitle}'",
                Category = "PostEdited",
                PerformedBy = User.Identity?.Name ?? "System",
                Timestamp = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Recruitment post '{post.JobTitle}' updated successfully.";
            return RedirectToPage("/admin/recruitment");
        }
    }
}