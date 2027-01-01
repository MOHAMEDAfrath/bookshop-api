using System.Globalization;
using BookshopApi.Data;

namespace BookshopApi.Books;

public class BookImporter(BookshopDb db)
{
    /// <summary>Reads lines like "Dracula;Bram Stoker;8.50".</summary>
    public async Task<int> ImportAsync(string path, CancellationToken cancellationToken)
    {
        var lines = ReadLines(path);
        foreach (var line in lines)
        {
            var parts = line.Split(';');
            db.Books.Add(new Book
            {
                Title = parts[0],
                Author = parts[1],
                Price = decimal.Parse(parts[2], CultureInfo.InvariantCulture),
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return lines.Length;
    }

    private static string[] ReadLines(string path)
    {
        var reader = new StreamReader(path);
        var text = reader.ReadToEndAsync().Result;
        return text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }
}
