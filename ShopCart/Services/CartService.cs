using ShopCart.Models;

namespace ShopCart.Services;

/// <summary>
/// Блок 2. Корзина (ответственный: Rob707bib).
/// </summary>
public class CartService
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> GetItems() => _items;

    public bool TryAddItem(Product product, int quantity, out string error)
    {
        error = string.Empty;

        if (quantity <= 0)
        {
            error = "Количество должно быть больше 0.";
            return false;
        }

        var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing is not null)
        {
            existing.Quantity += quantity;
            existing.ProductName = product.Name;
            existing.UnitPrice = product.Price;
            return true;
        }

        _items.Add(new CartItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            UnitPrice = product.Price,
            Quantity = quantity
        });

        return true;
    }
}
