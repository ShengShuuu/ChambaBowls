using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChambaBowls.Data;
using ChambaBowls.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages.user
{
    [Authorize(Roles = "Employee")] // ✅ Only employees can access
    public class user_feedbackModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public user_feedbackModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<SelectListItem> EmployeeEmails { get; set; } = new List<SelectListItem>();

        // ===============================
        // GET: Load employees for dropdown
        // ===============================
        public async Task OnGetAsync()
        {
            EmployeeEmails = await _context.Users
                .Select(u => new SelectListItem
                {
                    Value = u.Email,
                    Text = u.FullName ?? u.Email
                })
                .ToListAsync();
        }

        // ===============================
        // POST: Submit feedback
        // ===============================
        public async Task<IActionResult> OnPostFeedbackAsync()
        {
            var submitterEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;

            if (string.IsNullOrEmpty(submitterEmail))
                return Unauthorized();

            var feedbackSubject = Request.Form["FeedbackSubject"].ToString();
            var feedbackContent = Request.Form["FeedbackContent"].ToString();
            var feedbackType = Request.Form["FeedbackType"].ToString();
            var feedbackDate = Request.Form["FeedbackDate"].ToString();

            if (string.IsNullOrEmpty(feedbackSubject) || string.IsNullOrEmpty(feedbackContent))
                return BadRequest();

            try
            {
                var submitterUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == submitterEmail);
                var submitterFullName = submitterUser?.FullName ?? submitterEmail;

                var note = new EmployeeNote
                {
                    Email = submitterEmail,
                    FullName = submitterFullName,
                    NoteType = "Feedback: " + feedbackType,
                    Content = $"Subject: {feedbackSubject}\n\n{feedbackContent}",
                    FiledBy = submitterEmail,
                    FiledByName = submitterFullName,
                    DateFiled = DateTime.Parse(feedbackDate)
                };

                _context.EmployeeNotes.Add(note);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Your feedback has been submitted successfully!";
                TempData["SuccessTitle"] = "Feedback Received";
                return RedirectToPage("/user/user_feedback");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        // ===============================
        // POST: Submit report
        // ===============================
        public async Task<IActionResult> OnPostReportAsync()
        {
            var submitterEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;

            if (string.IsNullOrEmpty(submitterEmail))
                return Unauthorized();

            var reportEmail = Request.Form["ReportEmail"].ToString();
            var reportSubject = Request.Form["ReportSubject"].ToString();
            var reportContent = Request.Form["ReportContent"].ToString();
            var reportType = Request.Form["ReportType"].ToString();
            var reportDate = Request.Form["ReportDate"].ToString();

            if (string.IsNullOrEmpty(reportEmail) || string.IsNullOrEmpty(reportSubject) || string.IsNullOrEmpty(reportContent))
                return BadRequest();

            try
            {
                var reportedUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == reportEmail);
                var reportedFullName = reportedUser?.FullName ?? reportEmail;

                var submitterUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == submitterEmail);
                var submitterFullName = submitterUser?.FullName ?? submitterEmail;

                var note = new EmployeeNote
                {
                    Email = reportEmail,
                    FullName = reportedFullName,
                    NoteType = "Report: " + reportType,
                    Content = $"Subject: {reportSubject}\n\nReported By: {submitterFullName}\n\n{reportContent}",
                    FiledBy = submitterEmail,
                    FiledByName = submitterFullName,
                    DateFiled = DateTime.Parse(reportDate)
                };

                _context.EmployeeNotes.Add(note);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Your report has been submitted successfully!";
                TempData["SuccessTitle"] = "Report Received";
                TempData["ReportedName"] = reportedFullName;
                return RedirectToPage("/user/user_feedback");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }
    }
}