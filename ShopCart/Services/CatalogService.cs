using ShopCart.Models;

namespace ShopCart.Services;

/// <summary>
/// Блок 1. Каталог товаров (ответственный: sv3nnee).
/// </summary>
public class CatalogService
{
    private readonly List<Product> _products = new();
    private int _nextId = 1;

    public IReadOnlyList<Product> GetAll() => _products;

    public Product? FindById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public bool TryAddProduct(string? name, decimal price, out Product? product, out string error)
    {
        product = null;
        error = string.Empty;

        var trimmedName = name?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(trimmedName))
        {
            error = "Название товара не может быть пустым.";
            return false;
        }

        if (price <= 0)
        {
            error = "Цена товара должна быть больше 0.";
            return false;
        }

        product = new Product
        {
            Id = _nextId++,
            Name = trimmedName,
            Price = price
        };

        _products.Add(product);
        return true;
    }

    // TODO (Issue #2, sv3nnee): реализовать изменение цены, изменение названия и удаление товара по ID.
}
