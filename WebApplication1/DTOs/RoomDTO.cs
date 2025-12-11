using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class RoomDTO
    {
        public int RoomId { get; set; }
        public int HostelId { get; set; }
        
        [Required]
        public string RoomNumber { get; set; } = string.Empty;
        
        [Range(1, 10, ErrorMessage = "Floor must be between 1 and 10")]
        public int? FloorNumber { get; set; }
        
        public string? WingName { get; set; }
        
        [Required]
        [RegularExpression("Single|Double|Triple", ErrorMessage = "Room type must be Single, Double, or Triple")]
        public string? RoomType { get; set; }
        
        [Range(1, 10, ErrorMessage = "Capacity must be between 1 and 10")]
        public int? Capacity { get; set; }
        
        public int? CurrentOccupancy { get; set; }
        public string? AvailabilityStatus { get; set; }
    }
}