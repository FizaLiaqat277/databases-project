using WebApplication1.DTOs;
using WebApplication1.Data.Models;

namespace WebApplication1.Interfaces
{
    public interface IStudentService
    {
        // Basic CRUD 
        Task<List<StudentDTO>> GetAllStudentsAsync();
        Task<StudentDTO?> GetStudentByIdAsync(int id);
        Task<StudentDTO> CreateStudentAsync(CreateStudentDTO studentDto); 
        Task<bool> UpdateStudentAsync(int id, StudentDTO studentDto);
        Task<bool> DeleteStudentAsync(int id);
        
        // Business Logic
        Task<bool> CheckStudentEligibilityAsync(int studentId, int semesterId);
        Task<List<StudentDTO>> GetStudentsByStatusAsync(string status);
        Task<List<StudentDTO>> SearchStudentsAsync(string searchTerm);
        
        // Views/Reports - These return VIEW MODELS (already DTOs)
        Task<List<StudentApplicationStatusView>> GetStudentApplicationHistoryAsync(int studentId);
        Task<decimal> GetStudentOutstandingBalanceAsync(int allocationId);
    }
}