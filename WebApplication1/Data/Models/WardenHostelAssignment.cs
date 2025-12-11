namespace WebApplication1.Data.Models
{
    public class WardenHostelAssignment
    {
        public int AssignmentId { get; set; }
        public int WardenId { get; set; }
        public int HostelId { get; set; }
        public DateTime? AssignmentStartDate { get; set; }
        public DateTime? AssignmentEndDate { get; set; }
        public string? AssignmentStatus { get; set; }

        // Navigation Properties
        public virtual Warden? Warden { get; set; }
        public virtual Hostel? Hostel { get; set; }
    }
}