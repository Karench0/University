namespace ElevatorCore;
public interface IElevatorState
{
    string Name { get; }
    void Call(Elevator e, int floor);
    void Load(Elevator e, double mass);
    void Unload(Elevator e, double mass);
    void RestorePower(Elevator e);
    void Advance(Elevator e);
}
