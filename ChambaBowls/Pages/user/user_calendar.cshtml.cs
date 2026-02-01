using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ChambaBowls.Data;
using ChambaBowls.Models;
using System.Text.Json;

namespace ChambaBowls.Pages.User
{
    [Authorize(Roles = "Employee")] // ✅ Only Employees can access
    public class user_calendarModel : PageModel
    {
        private readonly IConfiguration _config;
        private readonly ChambaBowlsContext _context;

        public List<Holiday> Holidays { get; set; } = new();
        public List<Announcement> Announcements { get; set; } = new();
        public int SelectedYear { get; set; } = DateTime.Now.Year;

        public user_calendarModel(IConfiguration config, ChambaBowlsContext context)
        {
            _config = config;
            _context = context;
        }

        public async Task OnGetAsync(int year = 0)
        {
            SelectedYear = year == 0 ? DateTime.Now.Year : year;

            // Load holidays from DB
            Holidays = await _context.Holidays
                .Where(h => h.Year == SelectedYear)
                .OrderBy(h => h.Date)
                .ToListAsync();

            // If no holidays, fetch from API
            if (!Holidays.Any())
                Holidays = await FetchAndSaveHolidays(SelectedYear);

            // Load announcements (read-only)
            Announcements = await _context.Announcements
                .Where(a => a.StartDate.Year == SelectedYear
                         || (a.EndDate.HasValue && a.EndDate.Value.Year == SelectedYear))
                .OrderBy(a => a.StartDate)
                .ToListAsync();
        }

        private async Task<List<Holiday>> FetchAndSaveHolidays(int year)
        {
            string apiKey = _config["HolidayApi:ApiKey"];
            string url = $"https://calendarific.com/api/v2/holidays?api_key={apiKey}&country=PH&year={year}";

            using var client = new HttpClient();
            var response = await client.GetStringAsync(url);
            var jsonDoc = JsonDocument.Parse(response);

            var holidays = jsonDoc.RootElement
                .GetProperty("response")
                .GetProperty("holidays")
                .EnumerateArray()
                .Select(h => new Holiday
                {
                    Date = DateTime.Parse(h.GetProperty("date").GetProperty("iso").GetString()!),
                    Name = h.GetProperty("name").GetString()!,
                    Year = year
                })
                .ToList();

            _context.Holidays.AddRange(holidays);
            await _context.SaveChangesAsync();

            return holidays;
        }
    }
}