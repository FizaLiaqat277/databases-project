using WebApplication1.DTOs;
using WebApplication1.Data.Models;

namespace WebApplication1.Interfaces
{
    public interface IComplaintService
    {
        // CRUD Operations
        Task<List<ComplaintDTO>> GetAllComplaintsAsync();
        Task<ComplaintDTO?> GetComplaintByIdAsync(int id);
        Task<ComplaintDTO> CreateComplaintAsync(CreateComplaintDTO complaintDto);
        Task<bool> UpdateComplaintAsync(int id, ComplaintDTO complaintDto);
        
        // Business Logic
        Task<List<ComplaintDTO>> GetComplaintsByStudentAsync(int studentId);
        Task<List<ComplaintDTO>> GetComplaintsByHostelAsync(int hostelId);
        Task<List<ComplaintDTO>> GetComplaintsByStatusAsync(string status);
        Task<List<ComplaintDTO>> GetPendingComplaintsAsync();
        
        // Using Stored Procedures
        Task<int> RegisterComplaintAsync(int studentId, int roomId, string category, string type, string description); // Uses your SP
        Task<bool> ResolveComplaintAsync(int complaintId, string? resolutionNotes); // Uses your SP
        
        // Using Functions
        Task<double> GetComplaintResolutionTimeAsync(int? hostelId, string? category); // Uses your function
        Task<int> GetWardenWorkloadAsync(int wardenId); // Uses your function
        
        // Using Views
        Task<List<PendingComplaintsView>> GetPendingComplaintsViewAsync();
        Task<List<WardenPerformanceView>> GetWardenPerformanceReportAsync();
        
        // Triggers will be handled in implementation (InsteadOfInsert)
        Task<bool> ValidateComplaintAsync(CreateComplaintDTO complaintDto);
    }
}