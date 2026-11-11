namespace ElevatorCore;
public class OverloadedState : ElevatorState
{
    public override string Name => "Перегружен";
    public override void Unload(Elevator e, double mass) => e.RemoveCargo(mass);
}
