namespace PrintXCore
{
    public sealed class Settings
    {
        public int Id { get; set; }
        public decimal BwPricePerPage { get; set; }
        public decimal ColorPricePerPage { get; set; }
        public string Currency { get; set; }
        public string ShopName { get; set; }
    }
}
