using System.ComponentModel.DataAnnotations;

namespace BooksShop.DTOs.Request
{
    public class ForgetPasswordRequest
    {
        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
    }
}
