namespace MarketGus.Models.DTOs.OrderDTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public int AddressId { get; set; }
        public string AddressFull { get; set; } = null!;
        public decimal Total { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}
