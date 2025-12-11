namespace WebApplication1.Data.Models
{
    public class PendingPaymentsSummaryView
    {
        public string StudentName { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public int AllocationId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public DateTime? AllocationDate { get; set; }
        public double OutstandingBalance { get; set; }
    }
}