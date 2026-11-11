namespace ElevatorMvc;
public class CompactView : IObserver
{
    private readonly ElevatorModel model;
    private readonly TextWriter output;
    public CompactView(ElevatorModel model, TextWriter output)
    { this.model=model; this.output=output; model.AddObserver(this); }
    public void Update() => output.WriteLine(
        $"[Кратко] {model.StateName}; этаж {model.CurrentFloor}; груз {model.Cargo} кг");
}
public class DetailView : IObserver
{
    private readonly ElevatorModel model;
    private readonly TextWriter output;
    public DetailView(ElevatorModel model, TextWriter output)
    { this.model=model; this.output=output; model.AddObserver(this); }
    public void Update()
    {
        output.WriteLine($"[Подробно] {model.CurrentFloor} -> {model.TargetFloor}; " +
            $"{model.Cargo}/{model.Capacity} кг; {model.StateName}");
        output.WriteLine("Сообщение: " + model.LastMessage);
    }
}
