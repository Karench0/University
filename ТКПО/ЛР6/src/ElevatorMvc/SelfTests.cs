using Checks;
namespace ElevatorMvc;
public static class SelfTests
{
    private class Counter : IObserver
    {
        public int Count {get;private set;}
        public void Update() => Count++;
    }
    public static void Run()
    {
        var model=new ElevatorModel();
        var c=new ElevatorController(model);
        var compactText=new StringWriter(); var detailText=new StringWriter();
        var compact=new CompactView(model,compactText);
        var detail=new DetailView(model,detailText);
        var counter=new Counter(); model.AddObserver(counter); model.AddObserver(counter);
        c.Execute("load 500");
        Check.True(model.Cargo==500 && counter.Count==1,"команда меняет модель, один сигнал");
        Check.True(compactText.ToString().Contains("500"),"первое представление обновилось");
        Check.True(detailText.ToString().Contains("500/1000"),"второе представление обновилось");
        c.Execute("call 3"); c.Execute("step"); c.Execute("step");
        Check.True(model.CurrentFloor==3 && model.StateName=="Покой","движение через контроллер");
        c.Execute("unload 500"); c.Execute("load 1001");
        Check.True(model.StateName=="Перегружен","State сохранен в MVC");
        c.Execute("unload 1001"); Check.True(model.Cargo==0,"снятие перегрузки");
        int before=counter.Count;
        foreach(string command in new[]{"call 0","load -1","load NaN","load Infinity","load abc","step extra","???",""})
            c.Execute(command);
        Check.True(counter.Count==before && model.Cargo==0,"ошибочные команды не изменяют модель");
        c.Execute("load 0,5"); Check.Near(0.5,model.Cargo,"русский десятичный разделитель");
        string oldCompact=compactText.ToString();
        model.RemoveObserver(compact); c.Execute("unload 0.5");
        Check.True(compactText.ToString()==oldCompact,"отписка первого представления");
        Check.True(detailText.ToString().Contains("0/1000"),"второе представление продолжает работу");
        before=counter.Count; model.Load(1);
        Check.True(counter.Count==before+1,"прямое изменение модели тоже уведомляет");
        var b=new ElevatorModel(probability:1); var bc=new ElevatorController(b);
        bc.Execute("call 2"); bc.Execute("step");
        Check.True(b.StateName=="Нет питания","MVC отключение");
        bc.Execute("power"); Check.True(b.StateName=="Движение","MVC восстановление");
        bc.Execute("load 1"); Check.True(b.StateName=="Авария","MVC авария");
        bc.Execute("power"); Check.True(b.StateName=="Авария","питание не устраняет аварию");
    }
}
