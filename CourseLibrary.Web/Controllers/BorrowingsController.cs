using CourseLibrary.Web.Services;
using CourseLibrary.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseLibrary.Web.Controllers;

public class BorrowingsController : Controller
{
    private readonly ILibraryService _libraryService;

    public BorrowingsController(
        ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    [HttpGet]
    public async Task<IActionResult> Create(
        int? bookId)
    {
        await LoadBooksAsync(bookId);

        var model = new CreateBorrowingViewModel
        {
            BookId = bookId ?? 0
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateBorrowingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadBooksAsync(model.BookId);

            return View(model);
        }

        bool success =
            await _libraryService.CreateBorrowingAsync(model);

        if (!success)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid borrowing data or selected book does not exist.");

            await LoadBooksAsync(model.BookId);

            return View(model);
        }

        return RedirectToAction(
            "Details",
            "Books",
            new { id = model.BookId });
    }

    private async Task LoadBooksAsync(
        int? selectedBookId = null)
    {
        var books = await _libraryService.GetBooksAsync();

        ViewBag.Books = new SelectList(
            books,
            "Id",
            "Title",
            selectedBookId);
    }
}
