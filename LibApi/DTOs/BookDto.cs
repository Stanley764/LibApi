using System.ComponentModel.DataAnnotations;

namespace LibApi.DTOs;

public class BookDto
{
    public long Id { get; set; }
    
    [Required, MinLength(1)]
    public required string Title { get; set; }
    
    [Required, Range(0, int.MaxValue)]
    public int Year { get; set; }
    
    [Required]
    public long AuthorId { get; set; }
    
    public AuthorDto? Author { get; set; }
}
