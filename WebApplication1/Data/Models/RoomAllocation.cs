namespace WebApplication1.Data.Models
{
    public class RoomAllocation
    {
        public int AllocationId { get; set; }
        public int StudentId { get; set; }
        public int RoomId { get; set; }
        public int SemesterId { get; set; }
        public string? BedPosition { get; set; }
        public DateTime? AllocationDate { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string? AllocationStatus { get; set; }

        // Navigation Properties
        public virtual Student? Student { get; set; }
        public virtual Room? Room { get; set; }
        public virtual Semester? Semester { get; set; }
        public virtual ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
    }
}