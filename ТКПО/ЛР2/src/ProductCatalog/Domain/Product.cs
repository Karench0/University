namespace ProductCatalog.Domain;

/// <summary>
/// Базовая абстракция товара. Любой наследник можно безопасно передать
/// в CatalogService вместо Product: общие правила и постусловия не меняются.
/// </summary>
public abstract class Product : IProductInfo
{
    protected Product(Guid id, string name, decimal price)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Идентификатор товара не может быть пустым.", nameof(id));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название товара не может быть пустым.", nameof(name));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Цена не может быть отрицательной.");

        Id = id;
        Name = name.Trim();
        Price = price;
    }

    public Guid Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public abstract string GetDescription();
}
