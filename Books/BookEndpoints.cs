using BookshopApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BookshopApi.Books;

public static class BookEndpoints
{
    public static void MapBooks(this WebApplication app)
    {
        app.MapGet("/books", async (BookshopDb db, CancellationToken cancellationToken) =>
            await db.Books.OrderBy(b => b.Title).ToListAsync(cancellationToken));

        app.MapGet("/books/{id:int}", async (int id, BookshopDb db, CancellationToken cancellationToken) =>
            await db.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken) is { } book
                ? Results.Ok(book)
                : Results.NotFound());
    }
}
