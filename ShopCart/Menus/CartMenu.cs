using ShopCart.Services;

namespace ShopCart.Menus;

/// <summary>
/// Консольное меню корзины (Блок 2 — Rob707bib, Issues #3 и #4).
/// </summary>
public static class CartMenu
{
    public static void Run(CartService cartService, CatalogService catalogService)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- Корзина ---");
            Console.WriteLine("1. Добавить товар в корзину");
            Console.WriteLine("2. Показать корзину");
            Console.WriteLine("3. Изменить количество позиции");
            Console.WriteLine("4. Удалить позицию из корзины");
            Console.WriteLine("5. Показать итоговую стоимость");
            Console.WriteLine("0. Назад в главное меню");
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите ID товара: ");
                    if (!int.TryParse(Console.ReadLine(), out var addId))
                    {
                        Console.WriteLine("Ошибка: некорректный ID.");
                        break;
                    }

                    var product = catalogService.FindById(addId);
                    if (product is null)
                    {
                        Console.WriteLine($"Ошибка: товар с ID {addId} не найден в каталоге.");
                        break;
                    }

                    Console.Write("Введите количество: ");
                    if (!int.TryParse(Console.ReadLine(), out var qty))
                    {
                        Console.WriteLine("Ошибка: введите целое число.");
                        break;
                    }

                    if (cartService.TryAddItem(product, qty, out var addError))
                        Console.WriteLine($"Товар \"{product.Name}\" добавлен в корзину.");
                    else
                        Console.WriteLine($"Ошибка: {addError}");
                    break;

                case "2":
                    PrintCart(cartService);
                    break;

                case "3":
                    Console.Write("Введите ID товара в корзине: ");
                    if (!int.TryParse(Console.ReadLine(), out var editId))
                    {
                        Console.WriteLine("Ошибка: некорректный ID.");
                        break;
                    }

                    Console.Write("Введите новое количество: ");
                    if (!int.TryParse(Console.ReadLine(), out var newQty))
                    {
                        Console.WriteLine("Ошибка: введите целое число.");
                        break;
                    }

                    Console.WriteLine(cartService.TryUpdateQuantity(editId, newQty, out var editError)
                        ? "Количество обновлено."
                        : $"Ошибка: {editError}");
                    break;

                case "4":
                    Console.Write("Введите ID товара для удаления из корзины: ");
                    if (!int.TryParse(Console.ReadLine(), out var removeId))
                    {
                        Console.WriteLine("Ошибка: некорректный ID.");
                        break;
                    }

                    Console.WriteLine(cartService.TryRemoveItem(removeId, out var removeError)
                        ? "Позиция удалена из корзины."
                        : $"Ошибка: {removeError}");
                    break;

                case "5":
                    Console.WriteLine($"Итоговая стоимость корзины: {cartService.GetTotal():F2} руб.");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню. Повторите ввод.");
                    break;
            }
        }
    }

    private static void PrintCart(CartService cartService)
    {
        var items = cartService.GetItems();
        if (items.Count == 0)
        {
            Console.WriteLine("Корзина пуста.");
            return;
        }

        Console.WriteLine("Содержимое корзины:");
        foreach (var item in items)
        {
            Console.WriteLine($"  ID: {item.ProductId} | {item.ProductName} | {item.UnitPrice:F2} руб. x {item.Quantity} = {item.LineTotal:F2} руб.");
        }
        Console.WriteLine($"Итого: {cartService.GetTotal():F2} руб.");
    }
}
