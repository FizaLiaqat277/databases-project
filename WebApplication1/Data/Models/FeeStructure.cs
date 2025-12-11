namespace WebApplication1.Data.Models
{
    public class FeeStructure
    {
        public int FeeId { get; set; }
        public int SemesterId { get; set; }
        public string RoomType { get; set; } = string.Empty;
        public double FeeAmount { get; set; }

        // Navigation Properties
        public virtual Semester? Semester { get; set; }
    }
}