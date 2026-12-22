using ShopCart.Models;
using ShopCart.Services;

namespace ShopCart.Menus;

/// <summary>
/// Консольное меню заказов (Блок 3 — DarkLink1337, Issues #5 и #6).
/// </summary>
public static class OrderMenu
{
    public static void Run(OrderService orderService, CartService cartService)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- Заказы ---");
            Console.WriteLine("1. Оформить заказ из корзины");
            Console.WriteLine("2. Показать список заказов");
            Console.WriteLine("3. Показать состав заказа");
            Console.WriteLine("4. Изменить статус заказа");
            Console.WriteLine("0. Назад в главное меню");
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    if (orderService.TryCreateOrder(cartService.GetItems(), out var createdOrder, out var createError))
                    {
                        cartService.Clear();
                        Console.WriteLine($"Заказ №{createdOrder!.OrderNumber} оформлен на сумму {createdOrder.Total:F2} руб. Корзина очищена.");
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка: {createError}");
                    }
                    break;

                case "2":
                    PrintOrders(orderService.GetAll());
                    break;

                case "3":
                    Console.Write("Введите номер заказа: ");
                    if (!int.TryParse(Console.ReadLine(), out var viewNumber))
                    {
                        Console.WriteLine("Ошибка: некорректный номер заказа.");
                        break;
                    }

                    var order = orderService.FindByNumber(viewNumber);
                    if (order is null)
                    {
                        Console.WriteLine($"Ошибка: заказ №{viewNumber} не найден.");
                        break;
                    }

                    Console.WriteLine($"Заказ №{order.OrderNumber} | {order.CreatedAt:dd.MM.yyyy HH:mm} | Статус: {OrderService.FormatStatus(order.Status)}");
                    foreach (var item in order.Items)
                    {
                        Console.WriteLine($"  ID: {item.ProductId} | {item.ProductName} | {item.UnitPrice:F2} руб. x {item.Quantity} = {item.LineTotal:F2} руб.");
                    }
                    Console.WriteLine($"Итого: {order.Total:F2} руб.");
                    break;

                case "4":
                    Console.Write("Введите номер заказа: ");
                    if (!int.TryParse(Console.ReadLine(), out var statusOrderNumber))
                    {
                        Console.WriteLine("Ошибка: некорректный номер заказа.");
                        break;
                    }

                    Console.WriteLine("Новый статус: 1 — новый, 2 — выполнен, 3 — отменён");
                    Console.Write("Выберите статус: ");
                    OrderStatus? newStatus = Console.ReadLine()?.Trim() switch
                    {
                        "1" => OrderStatus.New,
                        "2" => OrderStatus.Completed,
                        "3" => OrderStatus.Cancelled,
                        _ => null
                    };

                    if (newStatus is null)
                    {
                        Console.WriteLine("Ошибка: неверный выбор статуса.");
                        break;
                    }

                    Console.WriteLine(orderService.TryChangeStatus(statusOrderNumber, newStatus.Value, out var statusError)
                        ? $"Статус заказа №{statusOrderNumber} изменён на «{OrderService.FormatStatus(newStatus.Value)}»."
                        : $"Ошибка: {statusError}");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню. Повторите ввод.");
                    break;
            }
        }
    }

    private static void PrintOrders(IReadOnlyList<Order> orders)
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("Заказов пока нет.");
            return;
        }

        Console.WriteLine("Список заказов:");
        foreach (var order in orders)
        {
            Console.WriteLine($"  №{order.OrderNumber} | {order.CreatedAt:dd.MM.yyyy HH:mm} | {OrderService.FormatStatus(order.Status)} | {order.Total:F2} руб.");
        }
    }
}
