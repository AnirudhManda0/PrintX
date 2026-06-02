using System;

namespace PrintXCore
{
    public sealed class PrintJobFilter
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string PrinterName { get; set; }
        public string PrintType { get; set; }
        public bool NeedsReviewOnly { get; set; }
    }
}
