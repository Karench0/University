using ProductCatalog.Domain;

namespace ProductCatalog.Repositories;

/// <summary>Абстракция хранилища, от которой зависит сервис высокого уровня.</summary>
public interface IProductRepository
{
    void Add(Product product);
    IReadOnlyCollection<Product> GetAll();
}
