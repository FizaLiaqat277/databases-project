namespace WebApplication1.Data.Models
{
    public class Hostel
    {
        public int HostelId { get; set; }
        public string HostelName { get; set; } = string.Empty;
        public string HostelGender { get; set; } = string.Empty;
        public int? TotalFloors { get; set; }
        public int? FloorCapacity { get; set; }

        // Navigation Properties
        public virtual ICollection<Room> Rooms { get; set; } = new HashSet<Room>();
        public virtual ICollection<Complaint> Complaints { get; set; } = new HashSet<Complaint>();
        public virtual ICollection<WardenHostelAssignment> WardenAssignments { get; set; } = new HashSet<WardenHostelAssignment>();
    }
}