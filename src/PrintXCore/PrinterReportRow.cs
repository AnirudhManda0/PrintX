namespace PrintXCore
{
    public sealed class PrinterReportRow
    {
        public string PrinterName { get; set; }
        public int Jobs { get; set; }
        public int Pages { get; set; }
        public int ColorJobs { get; set; }
        public int BlackAndWhiteJobs { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
