using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class leaveModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private const int PageSize = 10;

        public leaveModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<LeaveRequest> PagedLeaves { get; set; } = new();
        public List<string> StatusOptions { get; set; } = new() { "Pending", "Approved", "Rejected" };
        public string? SearchTerm { get; set; }
        public string? SelectedStatus { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public async Task OnGetAsync(string? search, string? status, int page = 1)
        {
            SearchTerm = search;
            SelectedStatus = status;
            CurrentPage = page;

            var query = _context.LeaveRequests
                .Include(l => l.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(l => l.User.Email.Contains(search));
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(l => l.Status == status);
            }

            var totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

            PagedLeaves = await query
                .OrderByDescending(l => l.StartDate)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        // ✅ Approve handler
        public async Task<IActionResult> OnPostApproveAsync(int id)
        {
            var request = await _context.LeaveRequests.FindAsync(id);
            if (request != null && request.Status == "Pending")
            {
                request.Status = "Approved";
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("leave", new { search = SearchTerm, status = SelectedStatus, page = CurrentPage });
        }

        // ✅ Reject handler
        public async Task<IActionResult> OnPostRejectAsync(int id)
        {
            var request = await _context.LeaveRequests.FindAsync(id);
            if (request != null && request.Status == "Pending")
            {
                request.Status = "Rejected";
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("leave", new { search = SearchTerm, status = SelectedStatus, page = CurrentPage });
        }
    }
}