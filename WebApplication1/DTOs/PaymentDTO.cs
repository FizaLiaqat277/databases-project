using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class PaymentDTO
    {
        public int PaymentId { get; set; }
        public int StudentId { get; set; }
        public int AllocationId { get; set; }
        
        [Range(0.01, 100000, ErrorMessage = "Amount must be between 0.01 and 100,000")]
        public double Amount { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }
        
        [Required]
        [RegularExpression("Pending|Paid|Overdue|Voided", ErrorMessage = "Invalid status")]
        public string? PaymentStatus { get; set; }
        
        public string? ReceiptNumber { get; set; }
    }
    
    public class MakePaymentDTO
    {
        [Required]
        public int AllocationId { get; set; }
        
        [Range(0.01, 100000)]
        public double Amount { get; set; }
        
        public string? ReceiptNumber { get; set; }
    }
}