namespace MarketGus.Models.DTOs.ReviewDTOs
{
    public class UserReviewDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string? ProductPhotoPath { get; set; }
        public int? Rating { get; set; }
        public string? Text { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

}
