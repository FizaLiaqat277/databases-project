using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class StudentDTO
    {
        public int StudentId { get; set; }
        
        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string StudentName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Roll number is required")]
        [StringLength(20, ErrorMessage = "Roll number cannot exceed 20 characters")]
        public string RollNumber { get; set; } = string.Empty;
        
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string? PhoneNumber { get; set; }
        
        public string? Program { get; set; }
        public string? AcademicYear { get; set; }
        public string? Gender { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string? Status { get; set; }
    }
    
    // For creating new students
    public class CreateStudentDTO
    {
        [Required]
        public string StudentName { get; set; } = string.Empty;
        
        [Required]
        public string RollNumber { get; set; } = string.Empty;
        
        public string? PhoneNumber { get; set; }
        public string? Program { get; set; }
        public string? AcademicYear { get; set; }
        public string? Gender { get; set; }
    }
}