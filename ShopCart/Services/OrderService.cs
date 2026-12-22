using ShopCart.Models;

namespace ShopCart.Services;

/// <summary>
/// Блок 3. Заказы (ответственный: DarkLink1337).
/// </summary>
public class OrderService
{
    private readonly List<Order> _orders = new();

    public IReadOnlyList<Order> GetAll() => _orders;

    // TODO (Блок 3, DarkLink1337): реализовать операции заказов:
    // - оформить корзину в заказ (нельзя оформить пустую корзину), присвоить номер заказа
    // - показать список заказов
    // - показать состав конкретного заказа по номеру
    // - изменить статус заказа (новый, выполнен, отменён)
}
