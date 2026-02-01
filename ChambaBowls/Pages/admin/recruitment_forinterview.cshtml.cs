using ChambaBowls.Data;
using ChambaBowls.Models;
using ChambaBowls.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class RecruitmentForInterviewModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly EmailSender _emailSender;

        public RecruitmentForInterviewModel(ChambaBowlsContext context, EmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        public List<JobApplication> ForInterviewApplicants { get; set; } = new();

        [BindProperty]
        public string CustomEmailBody { get; set; } = ""; // manual email

        public async Task OnGetAsync()
        {
            ForInterviewApplicants = await _context.JobApplications
                .Include(a => a.RecruitmentPost)
                .Where(a => a.Status == "ForInterview")
                .ToListAsync();
        }

        // Send manual custom email
        public async Task<IActionResult> OnPostSendEmailAsync(int id)
        {
            var app = await _context.JobApplications
                .Include(a => a.RecruitmentPost)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (app == null || app.Status != "ForInterview")
            {
                TempData["ErrorMessage"] = "Applicant not found or not in ForInterview status.";
                return RedirectToPage();
            }

            if (string.IsNullOrWhiteSpace(CustomEmailBody))
            {
                TempData["ErrorMessage"] = "Please write your email message before sending.";
                return RedirectToPage();
            }

            try
            {
                string subject = $"Interview Invitation – {app.RecruitmentPost?.JobTitle}";
                await _emailSender.SendEmailAsync(app.Email, subject, CustomEmailBody);

                TempData["SuccessMessage"] = $"Email sent to {app.FullName}.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to send email: {ex.Message}";
            }

            return RedirectToPage();
        }

        // Hire applicant and send automatic hire email
        public async Task<IActionResult> OnPostPassAsync(int id)
        {
            var app = await _context.JobApplications
                .Include(a => a.RecruitmentPost)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (app == null) return NotFound();

            app.Status = "Hired";
            await _context.SaveChangesAsync();

            // Automatically send hire email
            try
            {
                string subject = $"Congratulations! You are hired for {app.RecruitmentPost?.JobTitle}";
                string body = $@"
                    <p>Dear {app.FullName},</p>
                    <p>We are delighted to inform you that after careful consideration, you have been selected to join ChambaBowls as a <strong>{app.RecruitmentPost?.JobTitle}</strong>.</p>
                    <p>Our HR team will be creating your account soon and you will receive further instructions via email.</p>
                    <p>We are very excited to have you onboard and look forward to working with you!</p>
                    <p>Warm regards,<br/>ChambaBowls Recruitment Team</p>";

                await _emailSender.SendEmailAsync(app.Email, subject, body);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to send hire email: {ex.Message}";
            }

            TempData["SuccessMessage"] = $"Applicant {app.FullName} marked as Hired and email sent.";
            return RedirectToPage();
        }

        // Reject applicant and send automatic rejection email
        public async Task<IActionResult> OnPostRejectAsync(int id)
        {
            var app = await _context.JobApplications
                .Include(a => a.RecruitmentPost)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (app == null) return NotFound();

            app.Status = "Rejected";
            await _context.SaveChangesAsync();

            // Automatically send rejection email
            try
            {
                string subject = $"Application Update – {app.RecruitmentPost?.JobTitle}";
                string body = $@"
                    <p>Dear {app.FullName},</p>
                    <p>Thank you for applying for the <strong>{app.RecruitmentPost?.JobTitle}</strong> position at ChambaBowls. We truly appreciate the time and effort you invested in your application.</p>
                    <p>After careful consideration, we regret to inform you that we will not be moving forward with your application at this time.</p>
                    <p>We encourage you to apply again for future opportunities that match your skills and experience. We wish you the very best in your career journey.</p>
                    <p>Warm regards,<br/>ChambaBowls Recruitment Team</p>";

                await _emailSender.SendEmailAsync(app.Email, subject, body);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to send rejection email: {ex.Message}";
            }

            TempData["SuccessMessage"] = $"Applicant {app.FullName} marked as Rejected and email sent.";
            return RedirectToPage();
        }
    }
}
