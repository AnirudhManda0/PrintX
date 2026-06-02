using System;

namespace PrintXCore
{
    public sealed class ServiceRecord
    {
        public long Id { get; set; }
        public long ServiceId { get; set; }
        public decimal Price { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
