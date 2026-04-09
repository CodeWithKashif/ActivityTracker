using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ActivityTracker.Data;
using ActivityTracker.Models;

namespace ActivityTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? date, string? cats)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var selectedDate = string.IsNullOrWhiteSpace(date) ? today : DateOnly.Parse(date);
            var activeCats = ParseCategories(cats);
            var entries = await _db.Entries
                .Where(e => e.EntryDate == selectedDate && activeCats.Contains(e.Category))
                .OrderByDescending(e => e.CreatedAt).ToListAsync();
            var vm = new DayViewModel { Date = selectedDate, Entries = entries, ActiveCategories = activeCats };
            ViewBag.Cats = cats ?? "all";
            ViewBag.CalendarDots = await GetCalendarDots(selectedDate.Year, selectedDate.Month, activeCats);
            return View(vm);
        }

        public async Task<IActionResult> Week(string? date, string? cats)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var anchor = string.IsNullOrWhiteSpace(date) ? today : DateOnly.Parse(date);
            var weekStart = anchor.AddDays(-(int)anchor.DayOfWeek);
            var weekEnd = weekStart.AddDays(6);
            var activeCats = ParseCategories(cats);
            var entries = await _db.Entries
                .Where(e => e.EntryDate >= weekStart && e.EntryDate <= weekEnd && activeCats.Contains(e.Category))
                .OrderBy(e => e.EntryDate).ThenByDescending(e => e.CreatedAt).ToListAsync();
            var vm = new WeekViewModel
            {
                WeekStart = weekStart, WeekEnd = weekEnd, ActiveCategories = activeCats,
                Days = Enumerable.Range(0, 7).Select(i => weekStart.AddDays(i))
                    .Select(d => new DayGroup { Date = d, Entries = entries.Where(e => e.EntryDate == d).ToList() }).ToList(),
                ProductivitySummary = BuildProductivitySummary(entries),
                ReasonSummary = BuildReasonSummary(entries)
            };
            ViewBag.Cats = cats ?? "all";
            return View(vm);
        }

        public async Task<IActionResult> Month(int? year, int? month, string? cats)
        {
            var today = DateTime.Today;
            var y = year ?? today.Year; var m = month ?? today.Month;
            var activeCats = ParseCategories(cats);
            var from = new DateOnly(y, m, 1); var to = from.AddMonths(1).AddDays(-1);
            var entries = await _db.Entries
                .Where(e => e.EntryDate >= from && e.EntryDate <= to && activeCats.Contains(e.Category))
                .OrderBy(e => e.EntryDate).ThenByDescending(e => e.CreatedAt).ToListAsync();
            var vm = new MonthViewModel
            {
                Year = y, Month = m, ActiveCategories = activeCats,
                Days = Enumerable.Range(1, DateTime.DaysInMonth(y, m)).Select(d => new DateOnly(y, m, d))
                    .Select(d => new DayGroup { Date = d, Entries = entries.Where(e => e.EntryDate == d).ToList() }).ToList(),
                ProductivitySummary = BuildProductivitySummary(entries),
                ReasonSummary = BuildReasonSummary(entries)
            };
            ViewBag.Cats = cats ?? "all";
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveEntry(EntryFormViewModel form, string returnView, string? cats)
        {
            Entry entry;

            if (form.Id.HasValue) 
            {
                entry = await _db.Entries.FindAsync(form.Id.Value);
                if (entry is null) return NotFound();
            }
            
            else 
            { 
                entry = new Entry(); _db.Entries.Add(entry); 
            }
            entry.EntryDate = DateOnly.Parse(form.Date);
            entry.Category = form.Category; entry.Productivity = form.Productivity;
            entry.Note = form.Note?.Trim();
            entry.ReasonUnwell = form.ReasonUnwell; entry.ReasonHospital = form.ReasonHospital;
            entry.ReasonHousehold = form.ReasonHousehold; entry.ReasonGuests = form.ReasonGuests;
            entry.ReasonOther = form.ReasonOther;
            entry.ReasonOtherText = form.ReasonOther ? form.ReasonOtherText?.Trim() : null;
            entry.Links = NormalizeMultiline(form.Links); entry.ImageUrls = NormalizeMultiline(form.ImageUrls);
            await _db.SaveChangesAsync();
            var d = entry.EntryDate;
            return returnView switch
            {
                "Week" => RedirectToAction("Week", new { date = d.ToString("yyyy-MM-dd"), cats }),
                "Month" => RedirectToAction("Month", new { year = d.Year, month = d.Month, cats }),
                _ => RedirectToAction("Index", new { date = d.ToString("yyyy-MM-dd"), cats })
            };
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEntry(int id, string returnView, string? cats)
        {
            var entry = await _db.Entries.FindAsync(id);
            if (entry != null)
            {
                var d = entry.EntryDate; _db.Entries.Remove(entry); await _db.SaveChangesAsync();
                return returnView switch
                {
                    "Week" => RedirectToAction("Week", new { date = d.ToString("yyyy-MM-dd"), cats }),
                    "Month" => RedirectToAction("Month", new { year = d.Year, month = d.Month, cats }),
                    _ => RedirectToAction("Index", new { date = d.ToString("yyyy-MM-dd"), cats })
                };
            }
            return RedirectToAction("Index");
        }

        private static HashSet<Category> ParseCategories(string? cats)
        {
            if (string.IsNullOrWhiteSpace(cats) || cats == "all") return new HashSet<Category>(Enum.GetValues<Category>());
            return cats.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(c => Enum.TryParse<Category>(c, out var v) ? (Category?)v : null)
                .Where(c => c.HasValue).Select(c => c!.Value).ToHashSet();
        }

        private async Task<Dictionary<int, List<string>>> GetCalendarDots(int year, int month, HashSet<Category> cats)
        {
            var from = new DateOnly(year, month, 1); var to = from.AddMonths(1).AddDays(-1);
            return (await _db.Entries.Where(e => e.EntryDate >= from && e.EntryDate <= to && cats.Contains(e.Category))
                .Select(e => new { e.EntryDate.Day, Cat = e.Category.ToString() }).ToListAsync())
                .GroupBy(x => x.Day).ToDictionary(g => g.Key, g => g.Select(x => x.Cat).Distinct().ToList());
        }

        private static ProductivitySummary BuildProductivitySummary(List<Entry> entries) => new()
        {
            Poor = entries.Count(e => e.Productivity == Productivity.Poor),
            Fair = entries.Count(e => e.Productivity == Productivity.Fair),
            Good = entries.Count(e => e.Productivity == Productivity.Good),
        };

        private static ReasonSummary BuildReasonSummary(List<Entry> entries) => new()
        {
            Unwell = entries.Count(e => e.ReasonUnwell), Hospital = entries.Count(e => e.ReasonHospital),
            Household = entries.Count(e => e.ReasonHousehold), Guests = entries.Count(e => e.ReasonGuests),
            OtherReason = entries.Count(e => e.ReasonOther),
        };

        private static string? NormalizeMultiline(string? val) =>
            string.IsNullOrWhiteSpace(val) ? null
            : string.Join('\n', val.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()));
    }
}
