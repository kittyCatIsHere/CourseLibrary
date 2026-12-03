using System.ComponentModel.DataAnnotations;

namespace CourseLibrary.Web.Models;

public class Borrowing
{
    public int Id { get; set; }

    public int BookId { get; set; }

    [Required(ErrorMessage = "Borrower name is required.")]
    [MaxLength(150)]
    public string BorrowerName { get; set; } = string.Empty;

    public DateTime BorrowedAt { get; set; }

    public DateTime? ReturnedAt { get; set; }

    public Book Book { get; set; } = null!;
}
