
using CinemaSystem.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BooksShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;// = new();
        private readonly IRepository<Category> _categoryRepository;// = new();
        private readonly IRepository<Book> _bookRepository;// = new();
        private readonly ILogger<BooksController> _logger;

        public BooksController(ApplicationDbContext context, IRepository<Category> categoryRepository, IRepository<Book> bookRepository, ILogger<BooksController> logger)
        {
            _context = context;
            _bookRepository = bookRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAll(FilterBookRequest filterBookRequest, CancellationToken cancellationToken, [FromQuery] int page = 1)
        {
            const decimal discount = 50;
            var books = await _bookRepository.GetAsync(includes: [e => e.Category], tracked: false, cancellationToken: cancellationToken);

            #region Filter Book
            FilterBookResponse filterBookResponse = new();

            // Add Filter 
            if (filterBookRequest.Title is not null)
            {
                books = books.Where(e => e.Title.Contains(filterBookRequest.Title.Trim()));
                filterBookResponse.Title = filterBookRequest.Title;
            }

            if (filterBookRequest.minPrice is not null)
            {
                books = books.Where(e => e.Price - e.Price * e.Discount / 100 > filterBookRequest.minPrice);
                filterBookResponse.MinPrice = filterBookRequest.minPrice;
            }

            if (filterBookRequest.maxPrice is not null)
            {
                books = books.Where(e => e.Price - e.Price * e.Discount / 100 < filterBookRequest.maxPrice);
                filterBookResponse.MaxPrice = filterBookRequest.maxPrice;
            }

            if (filterBookRequest.categoryId is not null)
            {
                books = books.Where(e => e.CategoryId == filterBookRequest.categoryId);
                filterBookResponse.CategoryId = filterBookRequest.categoryId;
            }

          
           

            #endregion

            #region Pagination
            PaginationResponse paginationResponse = new();

            // Pagination
            paginationResponse.TotalPages = Math.Ceiling(books.Count() / 8.0);
            paginationResponse.CurrentPage = page;
            books = books.Skip((page - 1) * 8).Take(8); // 0 .. 8 
            #endregion

            return Ok(new
            {
                Books = books.AsEnumerable(),
                FilterBookResponse = filterBookResponse,
                PaginationResponse = paginationResponse
            });
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetOneAsync(e => e.Id == id, tracked: false, cancellationToken: cancellationToken);

            if (book is null)
                return NotFound();

            return Ok(book);
        }

        [HttpPost("")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create(CreateBookRequest createBookRequest, CancellationToken cancellationToken)
        {
            var transaction = _context.Database.BeginTransaction();

            Book book = createBookRequest.Adapt<Book>();

            try
            {
                if (createBookRequest.Img is not null && createBookRequest.Img.Length > 0)
                {
                    // Save Img in wwwroot
                    var fileTitle = Guid.NewGuid().ToString() + Path.GetExtension(createBookRequest.Img.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\book_images", fileTitle);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await createBookRequest.Img.CopyToAsync(stream);
                    }

                    // Save Img in db
                    book.MainImg = fileTitle;
                }

                // Save book in db
                var bookCreated = await _bookRepository.AddAsync(book, cancellationToken: cancellationToken);
                await _bookRepository.CommitAsync(cancellationToken);

               
                transaction.Commit();

                return CreatedAtAction(nameof(GetOne), new { id = book.Id }, new
                {
                    success_notifaction = "Add Book Successfully"
                });
            }
            catch (Exception ex)
            {
                // Logging
                _logger.LogError(ex.Message);
                transaction.Rollback();

                // Validation
                return BadRequest(new ErrorModelResponse
                {
                    Code = "Error While Saving the book",
                    Description = ex.Message,
                });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, UpdateBookRequest updateBookRequest, CancellationToken cancellationToken)
        {
            var bookInDb = await _bookRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (bookInDb is null)
                return NotFound();

            if (updateBookRequest.Img is not null)
            {
                if (updateBookRequest.Img.Length > 0)
                {
                    // Save Img in wwwroot
                    var fileTitle = Guid.NewGuid().ToString() + Path.GetExtension(updateBookRequest.Img.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\book_images", fileTitle);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await updateBookRequest.Img.CopyToAsync(stream);
                    }

                    // Remove old Img in wwwroot
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\book_images", bookInDb.MainImg);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);

                    // Save Img in db
                    bookInDb.MainImg = fileTitle;
                }
            }

            bookInDb.Title = updateBookRequest.Title;
            bookInDb.Description = updateBookRequest.Description;
            bookInDb.Status = updateBookRequest.Status;
            bookInDb.Discount = updateBookRequest.Discount;
            bookInDb.Price = updateBookRequest.Price;
            bookInDb.Quantity = updateBookRequest.Quantity;
            bookInDb.CategoryId = updateBookRequest.CategoryId;
           

            _bookRepository.Update(bookInDb);
            await _bookRepository.CommitAsync(cancellationToken);

           

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);

            if (book is null)
                return NotFound();

            // Remove old Img in wwwroot
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\book_images", book.MainImg);
            if (System.IO.File.Exists(oldPath))
                System.IO.File.Delete(oldPath);

          

            _bookRepository.Delete(book);
            await _bookRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

      
    }
}
