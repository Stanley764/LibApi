using LibApi.DTOs;
using LibApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibApi.Controllers;

[Route("books")]
[ApiController]
public class BooksController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] long? authorId)
    {
        var query = context.Books.Include(b => b.Author).AsQueryable();

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        return await query
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                AuthorId = b.AuthorId,
                Author = b.Author != null ? new AuthorDto
                {
                    Id = b.Author.Id,
                    FirstName = b.Author.FirstName,
                    LastName = b.Author.LastName
                } : null
            })
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookDto>> GetBook(long id)
    {
        var book = await context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            return NotFound();
        }

        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            AuthorId = book.AuthorId,
            Author = book.Author != null ? new AuthorDto
            {
                Id = book.Author.Id,
                FirstName = book.Author.FirstName,
                LastName = book.Author.LastName
            } : null
        };
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutBook(long id, BookDto bookDto)
    {
        if (id != bookDto.Id)
        {
            return BadRequest();
        }
        
        if (!context.Authors.Any(a => a.Id == bookDto.AuthorId))
        {
            return BadRequest("Autor nie istnieje");
        }

        var book = await context.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        book.Title = bookDto.Title;
        book.Year = bookDto.Year;
        book.AuthorId = bookDto.AuthorId;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BookExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> PostBook(BookDto bookDto)
    {
        var author = await context.Authors.FindAsync(bookDto.AuthorId);
        if (author == null)
        {
            return BadRequest("Autor nie istnieje");
        }

        var book = new Book
        {
            Title = bookDto.Title,
            Year = bookDto.Year,
            AuthorId = bookDto.AuthorId
        };

        context.Books.Add(book);
        await context.SaveChangesAsync();

        bookDto.Id = book.Id;
        bookDto.Author = new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };
        
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, bookDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(long id)
    {
        var book = await context.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        context.Books.Remove(book);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private bool BookExists(long id) => context.Books.Any(e => e.Id == id);
}
