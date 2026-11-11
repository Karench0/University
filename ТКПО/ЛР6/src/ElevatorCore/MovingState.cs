namespace ElevatorCore;
public class MovingState : ElevatorState
{
    public override string Name => "Движение";
    public override void Advance(Elevator e) => e.MoveOneFloor();
    // Попытка открыть грузовой отсек при движении вызывает аварийную блокировку.
    public override void Load(Elevator e, double mass) =>
        e.SetState(new EmergencyState(), "Авария: попытка загрузки в движении.");
    public override void Unload(Elevator e, double mass) =>
        e.SetState(new EmergencyState(), "Авария: попытка разгрузки в движении.");
}
