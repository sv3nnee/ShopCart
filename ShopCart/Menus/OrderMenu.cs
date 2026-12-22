using ShopCart.Models;
using ShopCart.Services;

namespace ShopCart.Menus;

/// <summary>
/// Консольное меню заказов (Блок 3 — DarkLink1337, Issue #5).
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
