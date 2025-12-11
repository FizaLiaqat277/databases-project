namespace WebApplication1.Data.Models
{
    public class Complaint
    {
        public int ComplaintId { get; set; }
        public int StudentId { get; set; }
        public int? RoomId { get; set; }
        public int HostelId { get; set; }
        public string? ComplaintCategory { get; set; }
        public string? ComplaintType { get; set; }
        public string? Description { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public DateTime? ResolutionDate { get; set; }
        public string? Status { get; set; }

        // Navigation Properties
        public virtual Student? Student { get; set; }
        public virtual Room? Room { get; set; }
        public virtual Hostel? Hostel { get; set; }
    }
}