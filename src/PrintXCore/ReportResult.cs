using System.Collections.Generic;

namespace PrintXCore
{
    public sealed class ReportResult
    {
        public int TotalJobs { get; set; }
        public int TotalPages { get; set; }
        public int TotalColorJobs { get; set; }
        public int TotalBlackAndWhiteJobs { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal RevenueFromColorJobs { get; set; }
        public decimal RevenueFromBlackAndWhiteJobs { get; set; }
        public int JobsFlaggedForReview { get; set; }
        public IReadOnlyList<PrinterReportRow> ByPrinter { get; set; }
    }
}
