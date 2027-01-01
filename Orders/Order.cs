namespace BookshopApi.Orders;

public class Order
{
    public int Id { get; set; }
    public required string CustomerEmail { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }
    public decimal Total { get; set; }
}
