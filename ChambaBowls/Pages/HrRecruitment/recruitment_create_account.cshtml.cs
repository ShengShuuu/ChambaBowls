using ChambaBowls.Data;
using ChambaBowls.Models;
using ChambaBowls.Services; // Import EmailSender
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ChambaBowls.Pages.HrRecruitment
{
    public class recruitment_create_accountModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly EmailSender _emailSender;

        public recruitment_create_accountModel(ChambaBowlsContext context, EmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        [BindProperty]
        public UserAccount Input { get; set; } = new();

        public int? ApplicationId { get; set; }

        public async Task OnGetAsync(int? id)
        {
            ApplicationId = id;

            if (id.HasValue)
            {
                var app = await _context.JobApplications
                    .Include(a => a.RecruitmentPost)
                    .FirstOrDefaultAsync(a => a.Id == id.Value);

                if (app != null)
                {
                    Input.FullName = app.FullName;
                    Input.Email = app.Email;
                    Input.JobTitle = app.RecruitmentPost?.JobTitle ?? "Employee";
                    Input.SystemRole = "Employee";
                }
            }
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (!ModelState.IsValid)
                return Page();

            // Ensure email is unique
            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Email == Input.Email);
            if (existing != null)
            {
                ModelState.AddModelError("Input.Email", "An account with this email already exists.");
                return Page();
            }

            // Store plain password temporarily for email
            var plainPassword = Input.PasswordHash;

            // Hash password before saving
            Input.PasswordHash = HashPassword(Input.PasswordHash);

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

                    //  Send account email using EmailSender service
                    var subject = "Your New ChambaBowls Account";
                    var body = $@"
                        <p>Hi {Input.FullName},</p>
                        <p>Your employee account has been created successfully.</p>
                        <p><strong>Email:</strong> {Input.Email}<br/>
                        <strong>Password:</strong> {plainPassword}</p>
                        <p>Please <a href='https://localhost:7009/login'>login here</a> and change your password immediately to keep your account secure.</p>
                        <p>Thank you!</p>";

                    await _emailSender.SendEmailAsync(Input.Email, subject, body);
                }
            }

            TempData["SuccessMessage"] = "Employee account created successfully and email sent.";
            return RedirectToPage("/admin/recruitment");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
