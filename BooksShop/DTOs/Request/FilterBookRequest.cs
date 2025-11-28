namespace BooksShop.DTOs.Request
{
    public record FilterBookRequest (
        string Title, decimal? minPrice, decimal? maxPrice, int? categoryId,  bool isHot
    );
}
