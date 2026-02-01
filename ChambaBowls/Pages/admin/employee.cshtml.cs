using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")] // ✅ Only Admins can access this page
    public class employeeModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private const int PageSize = 10;

        public employeeModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<UserAccount> PagedUsers { get; set; } = new();
        public List<string> JobTitles { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? SelectedJobTitle { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public async Task OnGetAsync(string? search, string? jobTitle, int page = 1)
        {
            SearchTerm = search;
            SelectedJobTitle = jobTitle;
            CurrentPage = page;

            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u =>
                    u.Email.Contains(search) ||
                    u.SystemRole.Contains(search));
            }

            if (!string.IsNullOrEmpty(jobTitle))
            {
                query = query.Where(u => u.JobTitle == jobTitle);
            }

            var totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

            PagedUsers = await query
                .OrderBy(u => u.JobTitle)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            JobTitles = await _context.Users
                .Select(u => u.JobTitle)
                .Distinct()
                .ToListAsync();
        }
    }
}