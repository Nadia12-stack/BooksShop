using BooksShop.Models;
using System.ComponentModel.DataAnnotations;

namespace CinemaSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book Tittle is required.")]
        public string Title { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }

        public DateTime Year { get; set; }

        public bool Status { get; set; }

        [Range(0, 10000, ErrorMessage = "Price must be between 0 and 10,000.")]
        public decimal Price { get; set; }

        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
        public decimal Discount { get; set; }

        public String? DiscountCode{ get; set; }

        [Range(0, 5, ErrorMessage = "Rate must be between 0 and 5.")]
        public double?Rate { get; set; }
        public int Review { get; set; }

        public string MainImg { get; set; } = string.Empty;
       

        [Required(ErrorMessage = "Category selection is required.")]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        [Required(ErrorMessage = "Publisher selection is required.")]
        public int PublisherId { get; set; }
        public Publisher publisher { get; set; } = null!;

        [Required(ErrorMessage = "Auther selection is required.")]
        public int AutherId { get; set; }
        public Auther auther { get; set; } = null!;

       

    }
}
