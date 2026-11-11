namespace ProductCatalog.Domain;

public sealed class Toy : Product, IPlayable
{
    public Toy(Guid id, string name, decimal price, int minimumAge)
        : base(id, name, price)
    {
        if (minimumAge is < 0 or > 18)
            throw new ArgumentOutOfRangeException(nameof(minimumAge), "Возраст должен быть от 0 до 18 лет.");
        MinimumAge = minimumAge;
    }

    public int MinimumAge { get; }

    public override string GetDescription() =>
        $"Игрушка «{Name}», от {MinimumAge} лет, цена {Price:F2} руб.";

    public string Play() => $"Игрушка «{Name}» готова к игре.";
}
