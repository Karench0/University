namespace StructuralPatterns;
public enum TourKind { Beach, Excursion, Ski }
public enum Country { Russia, Turkey, Austria }
public enum Meals { Two, Three, AllInclusive }
public class TourOptions
{
    public int Days { get; }
    public Country Country { get; }
    public int Stars { get; }
    public Meals Meals { get; }
    public TourOptions(int days, Country country, int stars, Meals meals)
    {
        if (days < 1 || days > 365) throw new ArgumentOutOfRangeException(nameof(days));
        if (stars < 1 || stars > 5) throw new ArgumentOutOfRangeException(nameof(stars));
        if (!Enum.IsDefined(country)) throw new ArgumentOutOfRangeException(nameof(country));
        if (!Enum.IsDefined(meals)) throw new ArgumentOutOfRangeException(nameof(meals));
        Days = days; Country = country; Stars = stars; Meals = meals;
    }
}
