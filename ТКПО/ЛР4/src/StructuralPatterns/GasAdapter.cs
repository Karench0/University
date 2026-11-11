namespace StructuralPatterns;
public interface IGasTarget
{
    void ModifVolume(double dV);
    double GetDp(int T0, int T1);
    string Passport();
}
// Адаптер КЛАССОВ: наследование GasCylinder и реализация целевого интерфейса.
public class GasAdapter : GasCylinder, IGasTarget
{
    public GasAdapter(double volume, double mass, double molar) : base(volume, mass, molar) { }
    public void ModifVolume(double dV)
    {
        if (!double.IsFinite(dV)) throw new ArgumentOutOfRangeException(nameof(dV));
        double newVolume = Volume + dV;
        Positive(newVolume, nameof(dV));
        Volume = newVolume;
    }
    public double GetDp(int T0, int T1) => GetPressure(T1) - GetPressure(T0);
    public string Passport() => "Паспорт баллона: " + base.ToString();
}
