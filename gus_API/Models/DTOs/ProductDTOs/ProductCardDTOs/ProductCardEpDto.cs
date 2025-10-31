namespace gus_API.Models.DTOs.ProductDTOs.ProductCardDTOs
{
    public class ProductCardEpDto
    {
        public List<ProductCardDto> Products { get; set; } = new();
        public string MagazineName { get; set; } = string.Empty;
        public string EpName { get; set; } = string.Empty;
        public decimal AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }
}
