namespace StructuralPatterns;
public class GasCylinder
{
    protected double Volume;
    protected double Mass;
    protected double Molar;
    public GasCylinder(double volume, double mass, double molar)
    {
        Positive(volume, nameof(volume)); Positive(mass, nameof(mass));
        Positive(molar, nameof(molar));
        Volume = volume; Mass = mass; Molar = molar;
    }
    protected static void Positive(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0) throw new ArgumentOutOfRangeException(name);
    }
    public double AmountOfMatter() => Mass / Molar;
    public double GetPressure(int T)
    {
        if (T <= 0) throw new ArgumentOutOfRangeException(nameof(T), "Температура в К должна быть > 0.");
        // Все единицы СИ: кг, м3, кг/моль, К. Ответ в паскалях.
        double pressure = AmountOfMatter() * 8.31 * T / Volume;
        if (!double.IsFinite(pressure)) throw new OverflowException("Давление вне диапазона double.");
        return pressure;
    }
    public override string ToString() =>
        $"V={Volume} м3; m={Mass} кг; M={Molar} кг/моль";
}
