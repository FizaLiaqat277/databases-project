namespace WebApplication1.Data.Models
{
    public class RoomAvailabilityView
    {
        public int RoomId { get; set; }
        public int HostelId { get; set; }
        public string HostelName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public int? Capacity { get; set; }
        public int? CurrentOccupancy { get; set; }
        public int AvailableBeds { get; set; }
        public string OccupancyStatus { get; set; } = string.Empty;
    }
}