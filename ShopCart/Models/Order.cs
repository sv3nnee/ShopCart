namespace ShopCart.Models;

/// <summary>
/// Оформленный заказ (Блок 3).
/// </summary>
public class Order
{
    public int OrderNumber { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public List<CartItem> Items { get; set; } = new();

    public decimal Total => Items.Sum(item => item.LineTotal);
}
