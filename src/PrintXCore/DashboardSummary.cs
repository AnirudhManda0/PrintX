namespace PrintXCore
{
    public sealed class DashboardSummary
    {
        public int JobsToday { get; set; }
        public int PagesToday { get; set; }
        public decimal RevenueToday { get; set; }
        public int JobsThisMonth { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public decimal ServiceRevenueToday { get; set; }
        public decimal ServiceRevenueThisMonth { get; set; }
    }
}
