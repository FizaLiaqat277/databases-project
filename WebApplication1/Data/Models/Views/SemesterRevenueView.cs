namespace WebApplication1.Data.Models
{
    public class SemesterRevenueView
    {
        public string SemesterName { get; set; } = string.Empty;
        public int AcademicYear { get; set; }
        public double TotalExpectedFeeStructure { get; set; }
        public double TotalCollectedRevenue { get; set; }
        public double CalculatedOutstandingDebt { get; set; }
    }
}
