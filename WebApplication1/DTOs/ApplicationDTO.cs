using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class ApplicationDTO
    {
        public int ApplicationId { get; set; }
        public int StudentId { get; set; }
        public int SemesterId { get; set; }
        
        [RegularExpression("Single|Double|Triple", ErrorMessage = "Invalid room type")]
        public string? PreferredRoomType { get; set; }
        
        public DateTime? ApplicationDate { get; set; }
        
        [RegularExpression("Pending|Approved|Rejected", ErrorMessage = "Invalid status")]
        public string? ApplicationStatus { get; set; }
        
        public string? RejectionReason { get; set; }
    }
    
    public class SubmitApplicationDTO
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public int SemesterId { get; set; }
        
        [Required]
        [RegularExpression("Single|Double|Triple")]
        public string PreferredRoomType { get; set; } = string.Empty;
    }
}