using BookshopApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BookshopApi.Books;

public class BookSearch(BookshopDb db)
{
    public async Task<List<Book>> ByAuthorAsync(string author, CancellationToken cancellationToken)
    {
        return await db.Books
            .FromSqlRaw($"SELECT * FROM Books WHERE Author = '{author}'")
            .ToListAsync(cancellationToken);
    }

    public string CheapestTitle(List<Book> books, decimal maxPrice)
    {
        return books.OrderBy(b => b.Price).FirstOrDefault(b => b.Price <= maxPrice).Title;
    }
}
