namespace WebApplication1.Data.Models
{
    public class Semester
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public int? AcademicYear { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? SemesterStatus { get; set; }

        // Navigation Properties
        public virtual ICollection<AccommodationApplication> Applications { get; set; } = new HashSet<AccommodationApplication>();
        public virtual ICollection<RoomAllocation> Allocations { get; set; } = new HashSet<RoomAllocation>();
        public virtual ICollection<FeeStructure> FeeStructures { get; set; } = new HashSet<FeeStructure>();
    }
}