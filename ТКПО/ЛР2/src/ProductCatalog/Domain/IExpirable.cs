namespace ProductCatalog.Domain;

/// <summary>Возможность контроля срока годности для скоропортящихся товаров.</summary>
public interface IExpirable
{
    DateOnly ExpirationDate { get; }
    bool IsExpired(DateOnly onDate);
}
