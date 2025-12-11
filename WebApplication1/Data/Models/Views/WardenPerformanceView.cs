namespace WebApplication1.Data.Models
{
    public class WardenPerformanceView
    {
        public int WardenId { get; set; }
        public string WardenName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string HostelName { get; set; } = string.Empty;
        public int PendingComplaints { get; set; }
        public int ResolvedComplaints { get; set; }
        public int TotalComplaints { get; set; }
        public double ResolutionRate { get; set; }
        public double? AvgResolutionDays { get; set; }
        public DateTime? AssignmentStartDate { get; set; }
        public string AssignmentStatus { get; set; } = string.Empty;
    }
}