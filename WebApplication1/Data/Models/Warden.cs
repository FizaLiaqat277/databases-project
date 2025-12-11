namespace WebApplication1.Data.Models
{
    public class Warden
    {
        public int WardenId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? EmploymentStatus { get; set; }

        // Navigation Properties
        public virtual ICollection<WardenHostelAssignment> HostelAssignments { get; set; } = new HashSet<WardenHostelAssignment>();
    }
}
