namespace ElevatorCore;
public class Elevator
{
    private IElevatorState state = new IdleState();
    private readonly Random random;
    public int CurrentFloor { get; private set; } = 1;
    public int TargetFloor { get; private set; } = 1;
    public int TopFloor { get; }
    public double Capacity { get; }
    public double Cargo { get; private set; }
    public double PowerFailureProbability { get; }
    public string StateName => state.Name;
    public string LastMessage { get; private set; } = "Лифт готов.";
    public event Action? Changed;
    public Elevator(double capacity, double probability, int topFloor = 10, int seed = 18)
    {
        if (!double.IsFinite(capacity) || capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        if (!double.IsFinite(probability) || probability < 0 || probability > 1)
            throw new ArgumentOutOfRangeException(nameof(probability));
        if (topFloor < 1) throw new ArgumentOutOfRangeException(nameof(topFloor));
        Capacity = capacity; PowerFailureProbability = probability;
        TopFloor = topFloor; random = new Random(seed);
    }
    // Контекст делегирует операции текущему объекту состояния.
    public void Call(int floor)
    {
        if (floor < 1 || floor > TopFloor) throw new ArgumentOutOfRangeException(nameof(floor));
        state.Call(this, floor); Changed?.Invoke();
    }
    public void Load(double mass)
    {
        ValidateMass(mass); state.Load(this, mass); Changed?.Invoke();
    }
    public void Unload(double mass)
    {
        ValidateMass(mass); state.Unload(this, mass); Changed?.Invoke();
    }
    private static void ValidateMass(double mass)
    {
        if (!double.IsFinite(mass) || mass <= 0) throw new ArgumentOutOfRangeException(nameof(mass));
    }
    public void RestorePower() { state.RestorePower(this); Changed?.Invoke(); }
    public void Advance() { state.Advance(this); Changed?.Invoke(); }
    internal void Say(string message) => LastMessage = message;
    internal void SetState(IElevatorState next, string message)
    { state = next; Say(message); }
    internal void Start(int floor)
    {
        TargetFloor = floor;
        if (floor == CurrentFloor) Say("Лифт уже на этом этаже.");
        else SetState(new MovingState(), "Начато движение.");
    }
    internal void AddCargo(double mass)
    {
        double total = Cargo + mass;
        if (!double.IsFinite(total)) throw new ArgumentOutOfRangeException(nameof(mass));
        Cargo = total;
        if (Cargo > Capacity) SetState(new OverloadedState(), "Перегрузка. Движение запрещено.");
        else Say("Груз загружен.");
    }
    internal void RemoveCargo(double mass)
    {
        if (mass > Cargo) { Say("Нельзя разгрузить больше имеющегося груза."); return; }
        Cargo -= mass;
        if (Cargo <= Capacity) SetState(new IdleState(), "Груз разгружен. Перегрузки нет.");
        else Say("Груз разгружен частично. Перегрузка сохраняется.");
    }
    internal void MoveOneFloor()
    {
        // Вероятность проверяется перед каждым шагом; при сбое этаж не меняется.
        if (random.NextDouble() < PowerFailureProbability)
        { SetState(new NoPowerState(), "Питание отключено. Цель сохранена."); return; }
        CurrentFloor += TargetFloor > CurrentFloor ? 1 : -1;
        if (CurrentFloor == TargetFloor) SetState(new IdleState(), "Прибытие на этаж.");
        else Say("Пройден один этаж.");
    }
    internal void Resume()
    {
        if (CurrentFloor == TargetFloor) SetState(new IdleState(), "Питание восстановлено.");
        else SetState(new MovingState(), "Питание восстановлено. Движение продолжено.");
    }
    public override string ToString() =>
        $"{StateName}: этаж {CurrentFloor}, цель {TargetFloor}, груз {Cargo}/{Capacity} кг. {LastMessage}";
}
