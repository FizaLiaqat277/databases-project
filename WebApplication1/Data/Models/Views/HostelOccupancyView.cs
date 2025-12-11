namespace WebApplication1.Data.Models
{
    public class HostelOccupancyView
    {
        public int HostelId { get; set; }
        public string HostelName { get; set; } = string.Empty;
        public int TotalCapacity { get; set; }
        public int TotalOccupied { get; set; }
        public int TotalAvailableBeds { get; set; }
        public double OccupancyRate { get; set; }
    }
}