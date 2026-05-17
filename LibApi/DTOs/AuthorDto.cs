using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace LibApi.DTOs;

public class AuthorDto
{
    public long Id { get; set; }
    
    [Required, MinLength(1)]
    [JsonPropertyName("first_name")]
    public required string FirstName { get; set; }
    
    [Required, MinLength(1)]
    [JsonPropertyName("last_name")]
    public required string LastName { get; set; }
}
