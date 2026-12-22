namespace ShopCart.Models;

/// <summary>
/// Позиция в корзине или в оформленном заказе (Блоки 2 и 3).
/// </summary>
public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}
