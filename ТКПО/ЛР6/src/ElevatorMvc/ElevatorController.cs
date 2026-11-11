using System.Globalization;
namespace ElevatorMvc;
public class ElevatorController
{
    private readonly ElevatorModel model;
    public ElevatorController(ElevatorModel model) { this.model=model; }
    public string Execute(string command)
    {
        string[] parts=command.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if(parts.Length==0) return "Введите команду.";
        try
        {
            if(parts.Length==2 && parts[0]=="call" && int.TryParse(parts[1],out int floor))
                model.Call(floor);
            else if(parts.Length==2 && (parts[0]=="load" || parts[0]=="unload") &&
                double.TryParse(parts[1].Replace(',', '.'),NumberStyles.Float,
                    CultureInfo.InvariantCulture,out double mass))
            {
                if(parts[0]=="load") model.Load(mass); else model.Unload(mass);
            }
            else if(parts.Length==1 && parts[0]=="step") model.Advance();
            else if(parts.Length==1 && parts[0]=="power") model.RestorePower();
            else return "Команды: call этаж, load кг, unload кг, step, power, exit";
            return "Команда обработана.";
        }
        catch(ArgumentException) { return "Неверное значение: этаж 1..10, масса > 0."; }
    }
}
