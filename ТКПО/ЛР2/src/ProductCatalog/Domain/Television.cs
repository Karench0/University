namespace ProductCatalog.Domain;

public sealed class Television : Product, IDisplayable
{
    public Television(Guid id, string name, decimal price, double diagonalInches, string resolution)
        : base(id, name, price)
    {
        if (diagonalInches <= 0)
            throw new ArgumentOutOfRangeException(nameof(diagonalInches));
        if (string.IsNullOrWhiteSpace(resolution))
            throw new ArgumentException("Разрешение не указано.", nameof(resolution));

        DiagonalInches = diagonalInches;
        Resolution = resolution.Trim();
    }

    public double DiagonalInches { get; }
    public string Resolution { get; }

    public override string GetDescription() =>
        $"Телевизор «{Name}», {DiagonalInches:F0}\", {Resolution}, цена {Price:F2} руб.";

    public string ShowImage() => $"Телевизор «{Name}» выводит изображение {Resolution}.";
}
