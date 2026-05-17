using LibApi.DTOs;
using LibApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibApi.Controllers;

[Route("copies")]
[ApiController]
public class CopiesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyDto>>> GetCopies()
    {
        return await context.Copies
            .Include(c => c.Book)
            .Select(c => new CopyDto
            {
                Id = c.Id,
                BookId = c.BookId,
                BookTitle = c.Book != null ? c.Book.Title : "tytuł nie znaleziony"
            })
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CopyDto>> GetCopy(long id)
    {
        var copy = await context.Copies
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (copy == null)
        {
            return NotFound();
        }

        return new CopyDto
        {
            Id = copy.Id,
            BookId = copy.BookId,
            BookTitle = copy.Book != null ? copy.Book.Title : "tytuł nie znaleziony"
        };
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCopy(long id, CopyDto copyDto)
    {
        if (id != copyDto.Id)
        {
            return BadRequest();
        }
        
        if (!context.Books.Any(b => b.Id == copyDto.BookId))
        {
            return BadRequest("Ksiazka nie istnieje");
        }

        var copy = await context.Copies.FindAsync(id);
        if (copy == null)
        {
            return NotFound();
        }

        copy.BookId = copyDto.BookId;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CopyExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<CopyDto>> PostCopy(CopyDto copyDto)
    {
        var book = await context.Books.FindAsync(copyDto.BookId);
        if (book == null)
        {
            return BadRequest("Nie istnieje taka książka");
        }

        var copy = new Copy
        {
            BookId = copyDto.BookId
        };

        context.Copies.Add(copy);
        await context.SaveChangesAsync();

        copyDto.Id = copy.Id;
        copyDto.BookTitle = book.Title;

        return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copyDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCopy(long id)
    {
        var copy = await context.Copies.FindAsync(id);
        if (copy == null)
        {
            return NotFound();
        }

        context.Copies.Remove(copy);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private bool CopyExists(long id) => context.Copies.Any(e => e.Id == id);
}
