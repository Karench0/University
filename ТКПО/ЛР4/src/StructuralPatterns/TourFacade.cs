namespace StructuralPatterns;
public class TourFacade
{
    private readonly BeachHoliday beach = new();
    private readonly ExcursionHoliday excursion = new();
    private readonly SkiHoliday ski = new();
    public decimal Calculate(TourKind kind, TourOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (kind == TourKind.Beach) return beach.Calculate(options);
        if (kind == TourKind.Excursion) return excursion.Calculate(options);
        if (kind == TourKind.Ski) return ski.Calculate(options);
        throw new ArgumentOutOfRangeException(nameof(kind));
    }
}
