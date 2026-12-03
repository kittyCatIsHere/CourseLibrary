using System.ComponentModel.DataAnnotations;

namespace CourseLibrary.Web.ViewModels;

public class CreateBorrowingViewModel
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a book.")]
    [Display(Name = "Book")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Borrower name is required.")]
    [MaxLength(150)]
    [Display(Name = "Borrower Name")]
    public string BorrowerName { get; set; } = string.Empty;
}
