namespace WebApplication1.Data.Models
{
    public class PendingComplaintsView
    {
        public int ComplaintId { get; set; }
        public string ComplaintCategory { get; set; } = string.Empty;
        public string ComplaintType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? SubmissionDate { get; set; }
        public int DaysPending { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int? FloorNumber { get; set; }
        public string WingName { get; set; } = string.Empty;
        public int HostelId { get; set; }
        public string HostelName { get; set; } = string.Empty;
        public int? WardenId { get; set; }
        public string WardenName { get; set; } = string.Empty;
        public string WardenEmail { get; set; } = string.Empty;
        public string WardenPhone { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
