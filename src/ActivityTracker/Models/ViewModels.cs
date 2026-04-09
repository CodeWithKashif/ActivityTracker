namespace ActivityTracker.Models
{
    public class EntryFormViewModel
    {
        public int? Id { get; set; }
        public string Date { get; set; } = "";
        public Category Category { get; set; } = Category.Teaching;
        public Productivity? Productivity { get; set; } = Models.Productivity.Good;
        public string? Note { get; set; }
        public bool ReasonUnwell { get; set; }
        public bool ReasonHospital { get; set; }
        public bool ReasonHousehold { get; set; }
        public bool ReasonGuests { get; set; }
        public bool ReasonOther { get; set; }
        public string? ReasonOtherText { get; set; }
        public string? Links { get; set; }
        public string? ImageUrls { get; set; }
    }

    public class DayViewModel
    {
        public DateOnly Date { get; set; }
        public List<Entry> Entries { get; set; } = new();
        public HashSet<Category> ActiveCategories { get; set; } = new(Enum.GetValues<Category>());
    }

    public class WeekViewModel
    {
        public DateOnly WeekStart { get; set; }
        public DateOnly WeekEnd { get; set; }
        public List<DayGroup> Days { get; set; } = new();
        public ProductivitySummary ProductivitySummary { get; set; } = new();
        public ReasonSummary ReasonSummary { get; set; } = new();
        public HashSet<Category> ActiveCategories { get; set; } = new(Enum.GetValues<Category>());
    }

    public class MonthViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
        public List<DayGroup> Days { get; set; } = new();
        public ProductivitySummary ProductivitySummary { get; set; } = new();
        public ReasonSummary ReasonSummary { get; set; } = new();
        public HashSet<Category> ActiveCategories { get; set; } = new(Enum.GetValues<Category>());
    }

    public class DayGroup
    {
        public DateOnly Date { get; set; }
        public List<Entry> Entries { get; set; } = new();
    }

    public class ProductivitySummary
    {
        public int Poor { get; set; }
        public int Fair { get; set; }
        public int Good { get; set; }
        public int Total => Poor + Fair + Good;
    }

    public class ReasonSummary
    {
        public int Unwell { get; set; }
        public int Hospital { get; set; }
        public int Household { get; set; }
        public int Guests { get; set; }
        public int OtherReason { get; set; }
        public int Total => Unwell + Hospital + Household + Guests + OtherReason;
    }
}
