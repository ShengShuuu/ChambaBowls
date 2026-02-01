using ChambaBowls.Data;
using ChambaBowls.Models;
using ChambaBowls.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class recruitment_create_accountModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly EmailSender _emailSender;
        private readonly PasswordHasher<UserAccount> _passwordHasher;

        public recruitment_create_accountModel(
            ChambaBowlsContext context,
            EmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
            _passwordHasher = new PasswordHasher<UserAccount>();
        }

        [BindProperty]
        public UserAccount Input { get; set; } = new();

        public int? ApplicationId { get; set; }

        public async Task OnGetAsync(int? id)
        {
            ApplicationId = id;

            if (!id.HasValue) return;

            var app = await _context.JobApplications
                .Include(a => a.RecruitmentPost)
                .FirstOrDefaultAsync(a => a.Id == id.Value);

            if (app == null) return;

            Input.FullName = app.FullName;
            Input.Email = app.Email;
            Input.JobTitle = app.RecruitmentPost?.JobTitle ?? "Employee";
            Input.SystemRole = "Employee";
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (!ModelState.IsValid)
                return Page();

            // Ensure email is unique
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == Input.Email);

            if (emailExists)
            {
                ModelState.AddModelError("Input.Email",
                    "An account with this email already exists.");
                return Page();
            }

            // Store plain password for email
            var plainPassword = Input.PasswordHash;

            // Secure password hashing
            Input.PasswordHash = _passwordHasher
                .HashPassword(Input, plainPassword);

            _context.Users.Add(Input);
            await _context.SaveChangesAsync();

            if (id.HasValue)
            {
                var app = await _context.JobApplications
                    .Include(a => a.RecruitmentPost)
                    .FirstOrDefaultAsync(a => a.Id == id.Value);

                if (app != null)
                {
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

                    // Prepare email
                    var subject = "Your New ChambaBowls Account";
                    var body = $@"
                        <p>Hi {Input.FullName},</p>
                        <p>Your employee account has been created successfully.</p>
                        <p>
                            <strong>Email:</strong> {Input.Email}<br/>
                            <strong>Password:</strong> {plainPassword}
                        </p>
                        <p>
                            Please <a href='https://localhost:7009/login'>
                            login here</a> and change your password immediately.
                        </p>
                        <p>Thank you!</p>";

                    try
                    {
                        await _emailSender.SendEmailAsync(
                            Input.Email, subject, body);

                        TempData["SuccessMessage"] =
                            "Employee account created successfully and email sent.";
                    }
                    catch
                    {
                        TempData["WarningMessage"] =
                            $"Account created successfully but failed to send email to {Input.Email}. Please notify the employee manually.";
                    }
                }
            }

            return RedirectToPage("/admin/recruitment");
        }
    }
}
