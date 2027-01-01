using BookshopApi.Books;
using BookshopApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BookshopApi.Orders;

public class CheckoutService(BookshopDb db, ILogger<CheckoutService> logger)
{
    public async Task<Order> CheckoutAsync(Order order, Book book, int discountPercent)
    {
        double discount = discountPercent / 100;
        order.Total = book.Price * order.Quantity * (decimal)(1 - discount);
        book.Stock -= order.Quantity;

        try
        {
            db.Orders.Add(order);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Could not save the order for book {BookId}", book.Id);
            throw ex;
        }

        NotifyWarehouseAsync(order);
        return order;
    }

    private async Task NotifyWarehouseAsync(Order order)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(50));
        logger.LogInformation("Warehouse told about order {OrderId}", order.Id);
    }
}
