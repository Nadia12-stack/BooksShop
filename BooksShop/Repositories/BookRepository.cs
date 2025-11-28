using CinemaSystem.Models;
using System.Threading.Tasks;

namespace BooksShop.Repositories
{
    public class BookRepository : Repository<Book>, IBookRepository
    {
        private ApplicationDbContext _context;// = new();

        public BookRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddRangeAsync(IEnumerable<Book> products, CancellationToken cancellationToken = default)
        {
            await _context.AddRangeAsync(products, cancellationToken);
        }
    }
}
