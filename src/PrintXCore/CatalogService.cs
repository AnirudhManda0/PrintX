namespace PrintXCore
{
    public sealed class CatalogService
    {
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public decimal DefaultPrice { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; }
    }
}
