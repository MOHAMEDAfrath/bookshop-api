using System.Net;
using System.Net.Mail;

namespace BookshopApi.Orders;

public class OrderEmailSender
{
    private const string SmtpPassword = "Bookshop-Mail-2026!";

    public async Task SendConfirmationAsync(Order order, CancellationToken cancellationToken)
    {
        using var client = new SmtpClient("smtp.bookshop.example", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential("orders@bookshop.example", SmtpPassword),
        };

        try
        {
            await client.SendMailAsync(
                "orders@bookshop.example",
                order.CustomerEmail,
                $"Your order {order.Id}",
                $"Thank you! Your total is {order.Total:0.00} euro.",
                cancellationToken);
        }
        catch (SmtpException)
        {
        }
    }
}
