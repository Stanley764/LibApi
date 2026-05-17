using System.ComponentModel.DataAnnotations;

namespace LibApi.Models;

public class Author
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Wpisz imię autora")]
    [Display(Name = "Imię autora")]
    public string FirstName { get; set; } = default!;
    
    [Required(ErrorMessage = "Wpisz nazwisko autora")]
    [Display(Name = "Nazwisko autora")]
    public string LastName { get; set; } = default!;
    
    public ICollection<Book>? Books { get; set; } = [];
}
