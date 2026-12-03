using System.ComponentModel.DataAnnotations;

namespace CourseLibrary.Web.ViewModels;

public class CreateBookViewModel
{
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN is required.")]
    [MaxLength(20)]
    [Display(Name = "ISBN")]
    public string Isbn { get; set; } = string.Empty;

    [Range(1901, int.MaxValue,
        ErrorMessage = "Published year must be greater than 1900.")]
    [Display(Name = "Published Year")]
    public int PublishedYear { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Please select an author.")]
    [Display(Name = "Author")]
    public int AuthorId { get; set; }
}
