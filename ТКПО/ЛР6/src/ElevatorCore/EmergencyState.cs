namespace ElevatorCore;
public class EmergencyState : ElevatorState
{
    public override string Name => "Авария";
    public override void RestorePower(Elevator e) =>
        e.Say("Авария не устраняется включением питания. Нужен техник.");
}
