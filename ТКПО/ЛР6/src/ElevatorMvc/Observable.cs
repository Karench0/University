namespace ElevatorMvc;
public class Observable
{
    private readonly List<IObserver> observers = new();
    public void AddObserver(IObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!observers.Contains(observer)) observers.Add(observer);
    }
    public void RemoveObserver(IObserver observer) => observers.Remove(observer);
    protected void NotifyUpdate()
    {
        // Копия позволяет наблюдателю отписаться во время уведомления.
        foreach (IObserver observer in observers.ToArray()) observer.Update();
    }
}
