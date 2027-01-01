namespace BookshopApi.Books;

public record BookReview(int BookId, int Stars, string Text);

public class BookReviews
{
    public double AverageStars(List<BookReview> reviews)
    {
        if (reviews.Count == 0)
        {
            return 0;
        }

        int stars = reviews.Sum(r => r.Stars);
        double average = (double)stars / reviews.Count;
        return average;
    }

    public string BestReview(List<BookReview> reviews)
    {
        return reviews.OrderByDescending(r => r.Stars).FirstOrDefault()?.Text ?? "No reviews yet";
    }
}
