using System.Globalization;
using ShopCart.Models;
using ShopCart.Services;

var catalogService = new CatalogService();
var cartService = new CartService();
var orderService = new OrderService();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Интернет-магазин ShopCart ===");
    Console.WriteLine("1. Каталог товаров (Блок 1 — sv3nnee)");
    Console.WriteLine("2. Корзина (Блок 2 — Rob707bib)");
    Console.WriteLine("3. Заказы (Блок 3 — DarkLink1337)");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите раздел: ");

    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            RunCatalogMenu(catalogService);
            break;
        case "2":
            ShowPlaceholder("Корзина (Блок 2 — Rob707bib)", cartService.GetItems().Count);
            break;
        case "3":
            ShowPlaceholder("Заказы (Блок 3 — DarkLink1337)", orderService.GetAll().Count);
            break;
        case "0":
            Console.WriteLine("Выход из программы.");
            return;
        default:
            Console.WriteLine("Неверный пункт меню. Повторите ввод.");
            break;
    }
}

static void RunCatalogMenu(CatalogService catalogService)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("--- Каталог товаров ---");
        Console.WriteLine("1. Добавить товар");
        Console.WriteLine("2. Показать все товары");
        Console.WriteLine("0. Назад в главное меню");
        Console.Write("Выберите действие: ");

        var choice = Console.ReadLine()?.Trim();

        switch (choice)
        {
            case "1":
                Console.Write("Введите название товара: ");
                var name = Console.ReadLine();

                Console.Write("Введите цену товара: ");
                var priceInput = Console.ReadLine();
                if (!TryParsePositivePrice(priceInput, out var price))
                {
                    Console.WriteLine("Ошибка: введите корректное положительное число для цены.");
                    break;
                }

                if (catalogService.TryAddProduct(name, price, out var product, out var error))
                {
                    Console.WriteLine($"Товар добавлен: ID {product!.Id} | {product.Name} | {product.Price:F2} руб.");
                }
                else
                {
                    Console.WriteLine($"Ошибка: {error}");
                }
                break;

            case "2":
                PrintProducts(catalogService.GetAll());
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Неверный пункт меню. Повторите ввод.");
                break;
        }
    }
}

static bool TryParsePositivePrice(string? input, out decimal price)
{
    price = 0;
    if (string.IsNullOrWhiteSpace(input))
    {
        return false;
    }

    var normalized = input.Trim().Replace(',', '.');
    return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out price) && price > 0;
}

static void PrintProducts(IReadOnlyList<Product> products)
{
    if (products.Count == 0)
    {
        Console.WriteLine("Каталог пока пуст.");
        return;
    }

    Console.WriteLine("Список товаров:");
    foreach (var product in products)
    {
        Console.WriteLine($"  ID: {product.Id} | {product.Name} | {product.Price:F2} руб.");
    }
}

static void ShowPlaceholder(string sectionName, int currentCount)
{
    Console.WriteLine($"[{sectionName}] Пока не реализовано. Записей в памяти: {currentCount}.");
}
