using System;

namespace PrintXCore
{
    public sealed class PrintJob
    {
        public long Id { get; set; }
        public string OperatorId { get; set; }
        public string ComputerName { get; set; }
        public string PrinterName { get; set; }
        public string DocumentName { get; set; }
        public string SourceJobKey { get; set; }
        public int Pages { get; set; }
        public string PrintType { get; set; }
        public string PaperSize { get; set; }
        public decimal PricePerPage { get; set; }
        public decimal TotalCost { get; set; }
        public bool NeedsReview { get; set; }
        public int DetectionLayer { get; set; }
        public long JobSizeBytes { get; set; }
        public string RawColor { get; set; }
        public int RawTotalPages { get; set; }
        public int RawCopies { get; set; }
        public bool IsDuplex { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
