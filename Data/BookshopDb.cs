using BookshopApi.Books;
using BookshopApi.Orders;
using Microsoft.EntityFrameworkCore;

namespace BookshopApi.Data;

public class BookshopDb(DbContextOptions<BookshopDb> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Dubliners", Author = "James Joyce", Price = 9.99m, Stock = 12 },
            new Book { Id = 2, Title = "Dracula", Author = "Bram Stoker", Price = 8.50m, Stock = 7 },
            new Book { Id = 3, Title = "Gulliver's Travels", Author = "Jonathan Swift", Price = 7.25m, Stock = 4 });
    }
}
