using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class recruitment_historyModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public recruitment_historyModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<RecruitmentHistory> History { get; set; } = new();
        public List<RecruitmentPost> AllPosts { get; set; } = new();

        // 🔍 Filter properties
        public string? SearchTerm { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Category { get; set; }
        public int? PostId { get; set; }

        public async Task OnGetAsync(string? searchTerm, DateTime? startDate, DateTime? endDate, string? category, int? postId)
        {
            SearchTerm = searchTerm;
            StartDate = startDate;
            EndDate = endDate;
            Category = category;
            PostId = postId;

            AllPosts = await _context.RecruitmentPosts
                .OrderByDescending(p => p.DatePosted)
                .ToListAsync();

            var query = _context.RecruitmentHistories
                .Include(h => h.RecruitmentPost)
                .Include(h => h.JobApplication)
                .AsQueryable();

            // 🔍 Apply search filter
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                query = query.Where(h =>
                    h.Action.Contains(SearchTerm) ||
                    (h.RecruitmentPost != null && h.RecruitmentPost.JobTitle.Contains(SearchTerm)) ||
                    (h.JobApplication != null && h.JobApplication.FullName.Contains(SearchTerm)) ||
                    (h.PerformedBy != null && h.PerformedBy.Contains(SearchTerm))
                );
            }

            //  Apply category filter
            if (!string.IsNullOrEmpty(Category))
            {
                query = query.Where(h => h.Category == Category);
            }

            //  Apply date filters
            if (StartDate.HasValue)
                query = query.Where(h => h.Timestamp >= StartDate.Value);

            if (EndDate.HasValue)
                query = query.Where(h => h.Timestamp <= EndDate.Value);

            //  Apply job post filter
            if (PostId.HasValue)
                query = query.Where(h => h.RecruitmentPostId == PostId.Value);

            History = await query
                .OrderByDescending(h => h.Timestamp)
                .ToListAsync();
        }
    }
}