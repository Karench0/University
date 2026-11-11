namespace Checks;
public static class Check
{
    public static int Count { get; private set; }
    public static void True(bool value, string name)
    {
        if (!value) throw new Exception("FAIL: " + name);
        Count++;
        Console.WriteLine("PASS: " + name);
    }
    public static void Near(double expected, double actual, string name)
    {
        True(double.IsFinite(actual) &&
            Math.Abs(expected - actual) <= 1e-8 * Math.Max(1, Math.Abs(expected)), name);
    }
    public static void Throws<T>(Action action, string name) where T : Exception
    {
        try { action(); }
        catch (T) { True(true, name); return; }
        throw new Exception("FAIL (нет ожидаемой ошибки): " + name);
    }
    public static int Run(Action tests)
    {
        try { tests(); Console.WriteLine($"Всего проверок: {Count}. Ошибок: 0."); return 0; }
        catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
    }
}
