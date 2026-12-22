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

    public bool TryUpdatePrice(int id, decimal newPrice, out string error)
    {
        error = string.Empty;

        if (newPrice <= 0)
        {
            error = "Новая цена должна быть больше 0.";
            return false;
        }

        var product = FindById(id);
        if (product is null)
        {
            error = $"Товар с ID {id} не найден.";
            return false;
        }

        product.Price = newPrice;
        return true;
    }

    public bool TryUpdateName(int id, string? newName, out string error)
    {
        error = string.Empty;

        var trimmedName = newName?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(trimmedName))
        {
            error = "Новое название не может быть пустым.";
            return false;
        }

        var product = FindById(id);
        if (product is null)
        {
            error = $"Товар с ID {id} не найден.";
            return false;
        }

        product.Name = trimmedName;
        return true;
    }

    public bool TryDeleteProduct(int id, out string error)
    {
        error = string.Empty;

        var product = FindById(id);
        if (product is null)
        {
            error = $"Товар с ID {id} не найден.";
            return false;
        }

        _products.Remove(product);
        return true;
    }
}
