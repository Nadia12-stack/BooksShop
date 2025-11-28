namespace BooksShop.DTOs.Request
{
    public class FilterBookResponse
    {
        public string? Title { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CategoryId { get; set; }
        public bool IsHot { get; set; }
    }
}
