using ChambaBowls.Data;
using ChambaBowls.Models;
using ChambaBowls.Services; //  bring in EmailSender
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages
{
    public class applyModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly EmailSender _emailSender; //  use EmailSender

        public applyModel(ChambaBowlsContext context, EmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        public List<RecruitmentPost> OpenPosts { get; set; } = new();

        [BindProperty]
        public IFormFile Resume { get; set; }

        public async Task OnGetAsync()
        {
            OpenPosts = await _context.RecruitmentPosts
                .Where(r => r.Status == "Open")
                .OrderByDescending(r => r.DatePosted)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostSubmitApplicationAsync(int postId, string FullName, string Email)
        {
            if (Resume == null || Resume.Length == 0)
            {
                ModelState.AddModelError("Resume", "Resume file is required.");
                return Page();
            }

            //  Validate file type
            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(Resume.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(ext))
            {
                ModelState.AddModelError("Resume", "Only PDF, Word, or image files are allowed.");
                return Page();
            }

            //  Validate file size (max 5MB)
            if (Resume.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("Resume", "File size must be less than 5MB.");
                return Page();
            }

            //  Save file
            var uploadsFolder = Path.Combine("wwwroot", "resumes");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await Resume.CopyToAsync(stream);
            }

            var application = new JobApplication
            {
                FullName = FullName,
                Email = Email,
                RecruitmentPostId = postId,
                DateApplied = DateTime.Now,
                Status = "Pending",
                ResumeFilePath = Path.Combine("resumes", uniqueFileName), // stored path
                ResumeOriginalName = Resume.FileName                     // keep original name
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            //  Fetch job post and get JobTitle
            var jobPost = await _context.RecruitmentPosts.FindAsync(postId);
            var jobTitle = jobPost?.JobTitle ?? $"Post #{postId}";

            //  Send email notifications
            // Notify HR (hardcoded or from RecruitmentPost.ContactEmail if available)
            await _emailSender.SendEmailAsync(
                "robinsontan.529@gmail.com",
                "New Job Application Submitted",
                $"<p><strong>{FullName}</strong> has applied for <strong>{jobTitle}</strong>.<br/>Email: {Email}</p>"
            );

            // Notify applicant
            await _emailSender.SendEmailAsync(
                Email,
                "Your Application to ChambaBowls",
                $"<p>Hi {FullName},<br/>Thank you for applying to <strong>{jobTitle}</strong>! We’ll review your application soon.</p>"
            );

            TempData["SuccessMessage"] = "Application submitted successfully!";
            return RedirectToPage("apply");
        }
    }
}