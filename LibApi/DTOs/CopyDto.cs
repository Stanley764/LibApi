using System.ComponentModel.DataAnnotations;

namespace LibApi.DTOs;

public class CopyDto
{
    public long Id { get; set; }
    
    [Required]
    public long BookId { get; set; }
    
    public string? BookTitle { get; set; }
}
