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
            ShowPlaceholder("Каталог товаров (Блок 1 — sv3nnee)", catalogService.GetAll().Count);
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

static void ShowPlaceholder(string sectionName, int currentCount)
{
    Console.WriteLine($"[{sectionName}] Пока не реализовано. Записей в памяти: {currentCount}.");
}
