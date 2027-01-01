using BookshopApi.Data;

namespace BookshopApi.Books;

public class PriceCache(BookshopDb db)
{
    private static readonly Dictionary<int, decimal> Prices = new();

    public async Task<decimal> GetPriceAsync(int bookId, CancellationToken cancellationToken)
    {
        if (Prices.ContainsKey(bookId))
        {
            return Prices[bookId];
        }

        var book = await db.Books.FindAsync([bookId], cancellationToken)
            ?? throw new KeyNotFoundException($"There is no book {bookId}.");

        Prices[bookId] = book.Price;
        return book.Price;
    }
}
