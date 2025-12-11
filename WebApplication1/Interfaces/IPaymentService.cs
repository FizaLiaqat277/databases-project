using WebApplication1.DTOs;
using WebApplication1.Data.Models;

namespace WebApplication1.Interfaces
{
    public interface IPaymentService
    {
        // CRUD Operations
        Task<List<PaymentDTO>> GetAllPaymentsAsync();
        Task<PaymentDTO?> GetPaymentByIdAsync(int id);
        Task<PaymentDTO> CreatePaymentAsync(MakePaymentDTO paymentDto);
        Task<bool> UpdatePaymentAsync(int id, PaymentDTO paymentDto);
        
        // Business Logic
        Task<List<PaymentDTO>> GetPaymentsByStudentAsync(int studentId);
        Task<List<PaymentDTO>> GetPaymentsByAllocationAsync(int allocationId);
        Task<List<PaymentDTO>> GetOverduePaymentsAsync();
        
        // Using Functions/Stored Procedures
        Task<decimal> CalculateOutstandingBalanceAsync(int allocationId); // Uses your function
        Task<bool> RecordPaymentAsync(int allocationId, double amount, DateTime dueDate, string receiptNumber); // Uses your SP
        Task<bool> GenerateSemesterFeesAsync(int semesterId); // Uses your SP
        
        // Using Views
        Task<List<PendingPaymentsSummaryView>> GetPendingPaymentsSummaryAsync();
        Task<List<SemesterRevenueView>> GetSemesterRevenueReportAsync();
        
        // Triggers will be handled in implementation (InsteadOfDelete)
        Task<bool> VoidPaymentAsync(int paymentId);
    }
}