using System.ComponentModel.DataAnnotations;

namespace LibApi.Models;

public class Book
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Wpisz tytuł książki")]
    [Display(Name = "Tytuł książki")]
    public string Title { get; set; } = default!;
    
    public Author? Author { get; set; }
    public long AuthorId { get; set; }
    
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Wpisz rok który jest większy niż zero.")]
    public int Year { get; set; }
    
    public ICollection<Copy>? Copies { get; set; } = [];
}
