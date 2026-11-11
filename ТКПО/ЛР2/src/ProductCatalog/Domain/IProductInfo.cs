namespace ProductCatalog.Domain;

/// <summary>
/// Минимальный контракт для клиента, которому нужно только отобразить товар.
/// </summary>
public interface IProductInfo
{
    string Name { get; }
    decimal Price { get; }
    string GetDescription();
}
