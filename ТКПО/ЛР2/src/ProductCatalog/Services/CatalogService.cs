using ProductCatalog.Domain;
using ProductCatalog.Repositories;

namespace ProductCatalog.Services;

/// <summary>
/// Сервис высокого уровня. Он не знает, где физически хранятся товары,
/// и поэтому зависит только от IProductRepository.
/// </summary>
public sealed class CatalogService(IProductRepository repository)
{
    private readonly IProductRepository _repository =
        repository ?? throw new ArgumentNullException(nameof(repository));

    public void Register(Product product) => _repository.Add(product);

    public IReadOnlyCollection<string> GetDescriptions() =>
        _repository.GetAll().Select(product => product.GetDescription()).ToArray();

    public decimal CalculateTotalPrice() => _repository.GetAll().Sum(product => product.Price);
}
