using CourseLibrary.Web.Data;
using CourseLibrary.Web.Models;
using CourseLibrary.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CourseLibrary.Web.Services;

public class LibraryService : ILibraryService
{
    private readonly LibraryDbContext _context;

    public LibraryService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<List<Author>> GetAuthorsAsync()
    {
        return await _context.Authors
            .AsNoTracking()
            .Include(a => a.Books)
            .OrderBy(a => a.LastName)
            .ToListAsync();
    }

    public async Task<Book?> GetBookDetailsAsync(int id)
    {
        return await _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.Borrowings
                .OrderByDescending(br => br.BorrowedAt))
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> CreateBookAsync(
        CreateBookViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Title) ||
            string.IsNullOrWhiteSpace(model.Isbn) ||
            model.Title.Length > 200 ||
            model.Isbn.Length > 20 ||
            model.PublishedYear <= 1900)
        {
            return false;
        }

        bool authorExists = await _context.Authors
            .AnyAsync(a => a.Id == model.AuthorId);

        if (!authorExists)
        {
            return false;
        }

        var book = new Book
        {
            Title = model.Title.Trim(),
            Isbn = model.Isbn.Trim(),
            PublishedYear = model.PublishedYear,
            AuthorId = model.AuthorId
        };

        _context.Books.Add(book);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CreateBorrowingAsync(
        CreateBorrowingViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.BorrowerName) ||
            model.BorrowerName.Length > 150)
        {
            return false;
        }

        bool bookExists = await _context.Books
            .AnyAsync(b => b.Id == model.BookId);

        if (!bookExists)
        {
            return false;
        }

        var borrowing = new Borrowing
        {
            BookId = model.BookId,
            BorrowerName = model.BorrowerName.Trim(),
            BorrowedAt = DateTime.UtcNow,
            ReturnedAt = null
        };

        _context.Borrowings.Add(borrowing);

        await _context.SaveChangesAsync();

        return true;
    }
}
