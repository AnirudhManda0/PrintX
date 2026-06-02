using System;

namespace PrintXCore
{
    public sealed class ServiceEntry
    {
        public int Id { get; set; }
        public int CatalogServiceId { get; set; }
        public string ServiceName { get; set; }
        public decimal AmountCharged { get; set; }
        public string OperatorId { get; set; }
        public string Notes { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
