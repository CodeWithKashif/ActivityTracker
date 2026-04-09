using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ActivityTracker.Models
{
    public enum Category { Teaching, Yoga, Gym, Study, Other }
    public enum Productivity { Poor, Fair, Good }

    public class Entry
    {
        public int Id { get; set; }

        [Required]
        public DateOnly EntryDate { get; set; }

        [Required]
        public Category Category { get; set; }

        public Productivity? Productivity { get; set; }

        [MaxLength(2000)]
        public string? Note { get; set; }

        // Reasons - stored as booleans
        public bool ReasonUnwell { get; set; }
        public bool ReasonHospital { get; set; }
        public bool ReasonHousehold { get; set; }
        public bool ReasonGuests { get; set; }
        public bool ReasonOther { get; set; }

        [MaxLength(500)]
        public string? ReasonOtherText { get; set; }

        // Links stored as newline-separated string
        [MaxLength(4000)]
        public string? Links { get; set; }

        // Image URLs stored as newline-separated string
        [MaxLength(4000)]
        public string? ImageUrls { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Helper: split links/images for display
        [NotMapped]
        public List<string> LinkList =>
            string.IsNullOrWhiteSpace(Links)
                ? new()
                : Links.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        [NotMapped]
        public List<string> ImageList =>
            string.IsNullOrWhiteSpace(ImageUrls)
                ? new()
                : ImageUrls.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        [NotMapped]
        public List<string> ReasonLabels
        {
            get
            {
                var list = new List<string>();
                if (ReasonUnwell) list.Add("Unwell");
                if (ReasonHospital) list.Add("Hospital visit");
                if (ReasonHousehold) list.Add("Household work");
                if (ReasonGuests) list.Add("Guests");
                if (ReasonOther && !string.IsNullOrWhiteSpace(ReasonOtherText))
                    list.Add(ReasonOtherText);
                else if (ReasonOther)
                    list.Add("Other reason");
                return list;
            }
        }
    }
}
