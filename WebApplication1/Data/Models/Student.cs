namespace WebApplication1.Data.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Program { get; set; }
        public string? AcademicYear { get; set; }
        public string? Gender { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string? Status { get; set; }

        // Navigation Properties
        public virtual ICollection<AccommodationApplication> Applications { get; set; } = new HashSet<AccommodationApplication>();
        public virtual ICollection<RoomAllocation> Allocations { get; set; } = new HashSet<RoomAllocation>();
        public virtual ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
        public virtual ICollection<Complaint> Complaints { get; set; } = new HashSet<Complaint>();
    }
}