using CinemaSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksShop.Repositories.IRepositories
{
    public interface IBookRepository : IRepository<Book>
    {
        Task AddRangeAsync(IEnumerable<Book> products, CancellationToken cancellationToken = default);
    }
}
