namespace ProductCatalog.Domain;

public sealed class Milk : Product, IExpirable
{
    public Milk(Guid id, string name, decimal price, double fatPercent, DateOnly expirationDate)
        : base(id, name, price)
    {
        if (fatPercent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(fatPercent));
        FatPercent = fatPercent;
        ExpirationDate = expirationDate;
    }

    public double FatPercent { get; }
    public DateOnly ExpirationDate { get; }

    public bool IsExpired(DateOnly onDate) => onDate > ExpirationDate;

    public override string GetDescription() =>
        $"Молоко «{Name}», {FatPercent:F1}%, годно до {ExpirationDate:dd.MM.yyyy}, цена {Price:F2} руб.";
}
