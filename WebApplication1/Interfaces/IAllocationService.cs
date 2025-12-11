using WebApplication1.DTOs;
using WebApplication1.Data.Models;

namespace WebApplication1.Interfaces
{
    public interface IAllocationService
    {
        // CRUD Operations
        Task<List<AllocationDTO>> GetAllAllocationsAsync();
        Task<AllocationDTO?> GetAllocationByIdAsync(int id);
        Task<AllocationDTO> CreateAllocationAsync(CreateAllocationDTO allocationDto);
        Task<bool> UpdateAllocationAsync(int id, AllocationDTO allocationDto);
        Task<bool> DeleteAllocationAsync(int id);
        
        // Business Logic
        Task<AllocationDTO?> GetAllocationByStudentAsync(int studentId, int semesterId);
        Task<List<AllocationDTO>> GetAllocationsByRoomAsync(int roomId);
        Task<List<AllocationDTO>> GetAllocationsByHostelAsync(int hostelId);
        
        // Using Stored Procedures
        Task<bool> AllocateRoomToStudentAsync(int studentId, int roomId, int semesterId, string? bedPosition);
        Task<bool> ProcessBulkCheckInsAsync(List<CreateAllocationDTO> allocations);
        
        // Triggers will be handled in implementation
        Task<bool> CheckInStudentAsync(int allocationId);
        Task<bool> CheckOutStudentAsync(int allocationId);
        
        // Views
        Task<List<RoomAllocation>> GetStudentAccommodationHistoryAsync(int studentId); // Uses your function
    }
}