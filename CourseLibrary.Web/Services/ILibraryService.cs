using CourseLibrary.Web.Models;
using CourseLibrary.Web.ViewModels;

namespace CourseLibrary.Web.Services;

public interface ILibraryService
{
    Task<List<Book>> GetBooksAsync();

    Task<List<Author>> GetAuthorsAsync();

    Task<Book?> GetBookDetailsAsync(int id);

    Task<bool> CreateBookAsync(CreateBookViewModel model);

    Task<bool> CreateBorrowingAsync(
        CreateBorrowingViewModel model);
}
