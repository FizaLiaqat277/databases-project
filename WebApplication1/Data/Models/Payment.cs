namespace WebApplication1.Data.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int StudentId { get; set; }
        public int AllocationId { get; set; }
        public double Amount { get; set; }
        public DateTime? DueDate { get; set; }
        public string? PaymentStatus { get; set; }
        public string? ReceiptNumber { get; set; }

        // Navigation Properties
        public virtual Student? Student { get; set; }
        public virtual RoomAllocation? Allocation { get; set; }
    }
}