using WebApplication1.DTOs;
using WebApplication1.Data.Models;

namespace WebApplication1.Interfaces
{
    public interface IApplicationService
    {
        // CRUD Operations
        Task<List<ApplicationDTO>> GetAllApplicationsAsync();
        Task<ApplicationDTO?> GetApplicationByIdAsync(int id);
        Task<ApplicationDTO> SubmitApplicationAsync(SubmitApplicationDTO applicationDto);
        Task<bool> UpdateApplicationStatusAsync(int id, string status, string? reason);
        Task<bool> DeleteApplicationAsync(int id);
        
        // Business Logic
        Task<List<ApplicationDTO>> GetPendingApplicationsAsync();
        Task<List<ApplicationDTO>> GetApplicationsByStudentAsync(int studentId);
        Task<List<ApplicationDTO>> GetApplicationsBySemesterAsync(int semesterId);
        
        // Using Stored Procedures
        Task<bool> ProcessApplicationAsync(int applicationId, string newStatus, string? rejectionReason);
        
        // Triggers will be handled in implementation
        Task<bool> ValidateApplicationAsync(int applicationId);
        
        // Views
        Task<List<StudentApplicationStatusView>> GetApplicationStatusReportAsync();
        Task<List<RoommatePreference>> GetRoommatePreferencesAsync(int applicationId);
    }
}