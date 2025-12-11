namespace WebApplication1.Data.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public int HostelId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int? FloorNumber { get; set; }
        public string? WingName { get; set; }
        public string? RoomType { get; set; }
        public int? Capacity { get; set; }
        public int? CurrentOccupancy { get; set; }
        public string? AvailabilityStatus { get; set; }

        // Navigation Properties
        public virtual Hostel? Hostel { get; set; }
        public virtual ICollection<RoomAllocation> Allocations { get; set; } = new HashSet<RoomAllocation>();
        public virtual ICollection<Complaint> Complaints { get; set; } = new HashSet<Complaint>();
    }
}