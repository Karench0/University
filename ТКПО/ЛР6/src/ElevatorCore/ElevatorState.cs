namespace ElevatorCore;
public abstract class ElevatorState : IElevatorState
{
    public abstract string Name { get; }
    public virtual void Call(Elevator e, int floor) => e.Say("Вызов запрещён: " + Name);
    public virtual void Load(Elevator e, double mass) => e.Say("Загрузка запрещена: " + Name);
    public virtual void Unload(Elevator e, double mass) => e.Say("Разгрузка запрещена: " + Name);
    public virtual void RestorePower(Elevator e) => e.Say("Восстановление питания не требуется: " + Name);
    public virtual void Advance(Elevator e) => e.Say("Шаг движения невозможен: " + Name);
}
