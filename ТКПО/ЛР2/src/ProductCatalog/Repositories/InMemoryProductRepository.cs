using ProductCatalog.Domain;

namespace ProductCatalog.Repositories;

public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = [];

    public void Add(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (_products.Any(item => item.Id == product.Id))
            throw new InvalidOperationException("Товар с таким идентификатором уже существует.");
        _products.Add(product);
    }

    public IReadOnlyCollection<Product> GetAll() => _products.AsReadOnly();
}
