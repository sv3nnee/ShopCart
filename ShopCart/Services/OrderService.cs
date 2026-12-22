using ShopCart.Models;

namespace ShopCart.Services;

/// <summary>
/// Блок 3. Заказы (ответственный: DarkLink1337).
/// </summary>
public class OrderService
{
    private readonly List<Order> _orders = new();
    private int _nextOrderNumber = 1;

    public IReadOnlyList<Order> GetAll() => _orders;

    public Order? FindByNumber(int orderNumber) =>
        _orders.FirstOrDefault(o => o.OrderNumber == orderNumber);

    public bool TryCreateOrder(IReadOnlyList<CartItem> cartItems, out Order? order, out string error)
    {
        order = null;
        error = string.Empty;

        if (cartItems.Count == 0)
        {
            error = "Нельзя оформить заказ: корзина пуста.";
            return false;
        }

        var copiedItems = cartItems.Select(item => new CartItem
        {
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            UnitPrice = item.UnitPrice,
            Quantity = item.Quantity
        }).ToList();

        order = new Order
        {
            OrderNumber = _nextOrderNumber++,
            CreatedAt = DateTime.Now,
            Status = OrderStatus.New,
            Items = copiedItems
        };

        _orders.Add(order);
        return true;
    }

    public bool TryChangeStatus(int orderNumber, OrderStatus newStatus, out string error)
    {
        error = string.Empty;

        var order = FindByNumber(orderNumber);
        if (order is null)
        {
            error = $"Заказ №{orderNumber} не найден.";
            return false;
        }

        order.Status = newStatus;
        return true;
    }

    public static string FormatStatus(OrderStatus status) => status switch
    {
        OrderStatus.New => "новый",
        OrderStatus.Completed => "выполнен",
        OrderStatus.Cancelled => "отменён",
        _ => "неизвестен"
    };
}
