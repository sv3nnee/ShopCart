namespace ShopCart.Models;

/// <summary>
/// Товар в каталоге магазина (Блок 1).
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
