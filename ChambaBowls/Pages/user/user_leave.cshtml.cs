using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChambaBowls.Pages.user
{
    [Authorize(Roles = "Employee")] // ✅ Only employees can access
    public class user_leaveModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public user_leaveModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<LeaveRequest> ApprovedLeaves { get; set; } = new();

        // ===============================
        // GET CURRENT USER ID FROM CLAIMS
        // ===============================
        private int CurrentUserId
        {
            get
            {
                var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        // ===============================
        // GET: Approved leaves for logged-in user
        // ===============================
        public async Task OnGetAsync()
        {
            ApprovedLeaves = await _context.LeaveRequests
                .Where(l => l.UserId == CurrentUserId && l.Status == "Approved")
                .OrderByDescending(l => l.StartDate)
                .ToListAsync();
        }

        // ===============================
        // POST: Submit new leave request
        // ===============================
        public async Task<IActionResult> OnPostAsync(string LeaveType, DateTime StartDate, DateTime EndDate)
        {
            var leave = new LeaveRequest
            {
                UserId = CurrentUserId,
                LeaveType = LeaveType,
                StartDate = StartDate,
                EndDate = EndDate,
                Status = "Pending"
            };

            _context.LeaveRequests.Add(leave);
            await _context.SaveChangesAsync();

            return RedirectToPage("user_leave");
        }
    }
}