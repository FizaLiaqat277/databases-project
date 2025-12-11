using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class AllocationDTO
    {
        public int AllocationId { get; set; }
        public int StudentId { get; set; }
        public int RoomId { get; set; }
        public int SemesterId { get; set; }
        public string? BedPosition { get; set; }
        public DateTime? AllocationDate { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        
        [RegularExpression("Active|Completed|Cancelled", ErrorMessage = "Invalid status")]
        public string? AllocationStatus { get; set; }
    }
    
    public class CreateAllocationDTO
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public int RoomId { get; set; }
        
        [Required]
        public int SemesterId { get; set; }
        
        public string? BedPosition { get; set; }
    }
}