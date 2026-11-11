namespace ElevatorCore;
public class IdleState : ElevatorState
{
    public override string Name => "Покой";
    public override void Call(Elevator e, int floor) => e.Start(floor);
    public override void Load(Elevator e, double mass) => e.AddCargo(mass);
    public override void Unload(Elevator e, double mass) => e.RemoveCargo(mass);
}
