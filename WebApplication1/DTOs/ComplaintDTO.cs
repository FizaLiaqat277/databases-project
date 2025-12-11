using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class ComplaintDTO
    {
        public int ComplaintId { get; set; }
        public int StudentId { get; set; }
        public int? RoomId { get; set; }
        public int HostelId { get; set; }
        
        [Required]
        public string? ComplaintCategory { get; set; }
        
        [Required]
        public string? ComplaintType { get; set; }
        
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        
        public DateTime? SubmissionDate { get; set; }
        public DateTime? ResolutionDate { get; set; }
        public string? Status { get; set; }
    }
    
    public class CreateComplaintDTO
    {
        [Required]
        public int StudentId { get; set; }
        
        public int? RoomId { get; set; }
        
        [Required]
        public string ComplaintCategory { get; set; } = string.Empty;
        
        [Required]
        public string ComplaintType { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}