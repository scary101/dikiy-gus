namespace GusWeb.Models.DTOs.ProductDTOs.ProductCardDTOs
{
    public class CartCardDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string? PhotoPath { get; set; }
        public int? Quantity { get; set; }
        public decimal FinalyPrice { get; set; }
        public int? Stock { get; set; }

    }
}
