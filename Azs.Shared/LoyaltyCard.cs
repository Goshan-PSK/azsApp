namespace Azs.Shared
{
    public class LoyaltyCard
    {
        public int Id { get; set; }
        public string CardNumber { get; set; }
        public string CustomerName { get; set; }
        public decimal BonusBalance { get; set; }
        public int DiscountPercent { get; set; }
    }
}
