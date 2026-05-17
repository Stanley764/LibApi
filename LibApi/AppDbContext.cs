using LibApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibApi;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Copy> Copies { get; set; }
}
