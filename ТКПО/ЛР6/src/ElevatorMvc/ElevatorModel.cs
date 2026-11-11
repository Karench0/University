using ElevatorCore;
namespace ElevatorMvc;
public class ElevatorModel : Observable
{
    private readonly Elevator elevator;
    public int CurrentFloor => elevator.CurrentFloor;
    public int TargetFloor => elevator.TargetFloor;
    public double Cargo => elevator.Cargo;
    public double Capacity => elevator.Capacity;
    public string StateName => elevator.StateName;
    public string LastMessage => elevator.LastMessage;
    public ElevatorModel(double capacity=1000, double probability=0, int seed=18)
    {
        elevator = new Elevator(capacity,probability,10,seed);
        // Модель сообщает всем представлениям об изменении лифта.
        elevator.Changed += NotifyUpdate;
    }
    public void Call(int floor) => elevator.Call(floor);
    public void Load(double mass) => elevator.Load(mass);
    public void Unload(double mass) => elevator.Unload(mass);
    public void RestorePower() => elevator.RestorePower();
    public void Advance() => elevator.Advance();
}
