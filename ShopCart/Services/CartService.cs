using ShopCart.Models;

namespace ShopCart.Services;

/// <summary>
/// Блок 2. Корзина (ответственный: Rob707bib).
/// </summary>
public class CartService
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> GetItems() => _items;

    // TODO (Блок 2, Rob707bib): реализовать операции корзины:
    // - положить товар в корзину по ID из каталога (проверять существование товара и количество > 0)
    // - изменить количество позиции
    // - удалить позицию из корзины
    // - показать корзину
    // - рассчитать итоговую стоимость
}
