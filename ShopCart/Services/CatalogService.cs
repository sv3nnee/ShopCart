using ShopCart.Models;

namespace ShopCart.Services;

/// <summary>
/// Блок 1. Каталог товаров (ответственный: sv3nnee).
/// </summary>
public class CatalogService
{
    private readonly List<Product> _products = new();

    public IReadOnlyList<Product> GetAll() => _products;

    // TODO (Блок 1, sv3nnee): реализовать операции каталога:
    // - добавить товар с названием и ценой (валидация пустого имени и цены > 0 через TryParse)
    // - вывести товары с ID
    // - изменить цену товара по ID
    // - изменить название товара по ID
    // - удалить товар по ID (с учётом связанных записей в корзине)
}
