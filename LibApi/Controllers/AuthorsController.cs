using LibApi.DTOs;
using LibApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibApi.Controllers;

[Route("authors")]
[ApiController]
public class AuthorsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAuthors()
    {
        return await context.Authors
            .Select(a => new AuthorDto
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName
            })
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AuthorDto>> GetAuthor(long id)
    {
        var author = await context.Authors.FindAsync(id);

        if (author == null)
        {
            return NotFound();
        }

        return new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutAuthor(long id, AuthorDto authorDto)
    {
        if (id != authorDto.Id)
        {
            return BadRequest();
        }

        var author = await context.Authors.FindAsync(id);
        if (author == null)
        {
            return NotFound();
        }

        author.FirstName = authorDto.FirstName;
        author.LastName = authorDto.LastName;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AuthorExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> PostAuthor(AuthorDto authorDto)
    {
        var author = new Author
        {
            FirstName = authorDto.FirstName,
            LastName = authorDto.LastName
        };

        context.Authors.Add(author);
        await context.SaveChangesAsync();

        authorDto.Id = author.Id;

        return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, authorDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(long id)
    {
        var author = await context.Authors.FindAsync(id);
        if (author == null)
        {
            return NotFound();
        }

        context.Authors.Remove(author);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private bool AuthorExists(long id) => context.Authors.Any(e => e.Id == id);
}
