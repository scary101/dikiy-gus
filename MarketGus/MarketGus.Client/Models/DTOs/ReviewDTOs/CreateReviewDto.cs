namespace MarketGus.Models.DTOs.ReviewDTOs
{
    public class CreateReviewDto
    {
        public int productId {  get; set; }
        public int? Rating { get; set; }
        public string? Text { get; set; }
    }
}
