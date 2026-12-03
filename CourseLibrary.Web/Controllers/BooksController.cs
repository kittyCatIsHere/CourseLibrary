using CourseLibrary.Web.Services;
using CourseLibrary.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseLibrary.Web.Controllers;

public class BooksController : Controller
{
    private readonly ILibraryService _libraryService;

    public BooksController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var books = await _libraryService.GetBooksAsync();

        return View(books);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _libraryService.GetBookDetailsAsync(id);

        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadAuthorsAsync();

        return View(new CreateBookViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateBookViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadAuthorsAsync(model.AuthorId);

            return View(model);
        }

        bool success =
            await _libraryService.CreateBookAsync(model);

        if (!success)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid book data or selected author does not exist.");

            await LoadAuthorsAsync(model.AuthorId);

            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadAuthorsAsync(
        int? selectedAuthorId = null)
    {
        var authors = await _libraryService.GetAuthorsAsync();

        ViewBag.Authors = new SelectList(
            authors.Select(a => new
            {
                a.Id,
                FullName = a.FirstName + " " + a.LastName
            }),
            "Id",
            "FullName",
            selectedAuthorId);
    }
}
