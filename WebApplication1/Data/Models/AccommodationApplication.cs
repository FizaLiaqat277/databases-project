namespace WebApplication1.Data.Models
{
    public class AccommodationApplication
    {
        public int ApplicationId { get; set; }
        public int StudentId { get; set; }
        public int SemesterId { get; set; }
        public string? PreferredRoomType { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public string? ApplicationStatus { get; set; }
        public string? RejectionReason { get; set; }

        // Navigation Properties
        public virtual Student? Student { get; set; }
        public virtual Semester? Semester { get; set; }
        public virtual ICollection<RoommatePreference> RoommatePreferences { get; set; } = new HashSet<RoommatePreference>();
    }
}