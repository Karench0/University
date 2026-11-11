namespace ElevatorCore;
public class NoPowerState : ElevatorState
{
    public override string Name => "Нет питания";
    public override void RestorePower(Elevator e) => e.Resume();
}
