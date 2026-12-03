using CourseLibrary.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseLibrary.Web.Controllers;

public class AuthorsController : Controller
{
    private readonly ILibraryService _libraryService;

    public AuthorsController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var authors =
            await _libraryService.GetAuthorsAsync();

        return View(authors);
    }
}
