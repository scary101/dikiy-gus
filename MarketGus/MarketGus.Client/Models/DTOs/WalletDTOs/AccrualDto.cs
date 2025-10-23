namespace MarketGus.Models.DTOs.WalletDTOs
{
    public class AccrualDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public decimal Commission { get; set; }
        public decimal Payout { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
