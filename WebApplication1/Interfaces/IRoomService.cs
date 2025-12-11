using WebApplication1.DTOs;
using WebApplication1.Data.Models;

namespace WebApplication1.Interfaces
{
    public interface IRoomService
    {
        // CRUD Operations
        Task<List<RoomDTO>> GetAllRoomsAsync();
        Task<RoomDTO?> GetRoomByIdAsync(int id);
        Task<RoomDTO> CreateRoomAsync(RoomDTO roomDto);
        Task<bool> UpdateRoomAsync(int id, RoomDTO roomDto);
        Task<bool> DeleteRoomAsync(int id);
        
        // Business Logic
        Task<List<RoomDTO>> GetAvailableRoomsAsync();
        Task<List<RoomDTO>> GetRoomsByHostelAsync(int hostelId);
        Task<List<RoomDTO>> GetRoomsByTypeAsync(string roomType);
        
        // Using Views/Functions
        Task<List<RoomAvailabilityView>> GetRoomAvailabilityDashboardAsync();
        Task<decimal> CalculateHostelOccupancyRateAsync(int hostelId);
        Task<List<RoomDTO>> GetAvailableRoomsByHostelAsync(int hostelId); // Uses your function
        
        // Triggers will be handled in implementation
        Task<bool> UpdateRoomOccupancyAsync(int roomId, int changeAmount);
    }
}