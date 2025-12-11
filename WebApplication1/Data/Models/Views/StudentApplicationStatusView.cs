namespace WebApplication1.Data.Models
{
    public class StudentApplicationStatusView
    {
        public int ApplicationId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string Program { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public int SemesterYear { get; set; }
        public string SemesterStatus { get; set; } = string.Empty;
        public string PreferredRoomType { get; set; } = string.Empty;
        public DateTime? ApplicationDate { get; set; }
        public string ApplicationStatus { get; set; } = string.Empty;
        public string RejectionReason { get; set; } = string.Empty;
        public int DaysSinceApplication { get; set; }
        public string ProcessingPriority { get; set; } = string.Empty;
        public string HasAllocation { get; set; } = string.Empty;
    }
}