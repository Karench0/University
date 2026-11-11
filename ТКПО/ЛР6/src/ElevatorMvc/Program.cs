using System.Text;
using ElevatorMvc;
Console.OutputEncoding=Encoding.UTF8;
if(args.Contains("--test")) return Checks.Check.Run(SelfTests.Run);
var model=new ElevatorModel(probability:args.Contains("--blackout")?1:0);
var compact=new CompactView(model,Console.Out);
var detail=new DetailView(model,Console.Out);
var controller=new ElevatorController(model);
compact.Update(); detail.Update();
if(args.Contains("--interactive"))
{
    Console.WriteLine("call этаж, load кг, unload кг, step, power, exit");
    string? command;
    while((command=Console.ReadLine())!=null && command!="exit")
        Console.WriteLine(controller.Execute(command));
}
else
{
    foreach(string command in new[]{"load 500","call 3","step","step","unload 500",
        "load 1001","call 2","unload 1001","call 4","load 1","power"})
    {
        Console.WriteLine("> "+command);
        Console.WriteLine(controller.Execute(command));
    }
}
// Представления можно отключить независимо друг от друга.
model.RemoveObserver(compact); model.RemoveObserver(detail);
return 0;
