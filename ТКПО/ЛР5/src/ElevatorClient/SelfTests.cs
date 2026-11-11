using Checks;
using ElevatorCore;
public static class SelfTests
{
    public static void Run()
    {
        var e = new Elevator(1000,0);
        Check.True(e.StateName=="Покой" && e.CurrentFloor==1,"начальное состояние");
        e.Call(1); Check.True(e.StateName=="Покой","вызов на текущий этаж");
        e.Load(1000); Check.Near(1000,e.Cargo,"ровно грузоподъемность");
        e.Call(3); Check.True(e.StateName=="Движение","начало движения");
        e.Call(5); Check.True(e.TargetFloor==3,"новый вызов при движении отклонен");
        e.Advance(); Check.True(e.CurrentFloor==2 && e.StateName=="Движение","один шаг");
        e.Advance(); Check.True(e.CurrentFloor==3 && e.StateName=="Покой","прибытие");
        e.Call(1); e.Advance(); e.Advance(); Check.True(e.CurrentFloor==1,"движение вниз");
        e.Load(1); Check.True(e.StateName=="Перегружен","перегрузка");
        e.Call(2); e.Load(50); e.Advance();
        Check.True(e.StateName=="Перегружен" && e.CurrentFloor==1 && e.Cargo==1001,"запреты при перегрузке");
        e.Unload(0.5); Check.True(e.StateName=="Перегружен","частичная разгрузка");
        e.Unload(0.5); Check.True(e.StateName=="Покой","снятие перегрузки на границе");
        e.Unload(1001); Check.Near(1000,e.Cargo,"избыточная разгрузка отклонена");
        e.Unload(1000); Check.Near(0,e.Cargo,"полная разгрузка");
        e.RestorePower(); e.Advance(); Check.True(e.StateName=="Покой","пустые команды в покое");
        var b = new Elevator(1000,1);
        b.Call(3); b.Advance();
        Check.True(b.StateName=="Нет питания" && b.CurrentFloor==1,"гарантированное отключение");
        b.Call(5); b.Load(1); b.Unload(1); b.Advance();
        Check.True(b.StateName=="Нет питания" && b.Cargo==0 && b.TargetFloor==3,"блокировки без питания");
        b.RestorePower(); Check.True(b.StateName=="Движение" && b.TargetFloor==3,"восстановление цели");
        b.Advance(); Check.True(b.StateName=="Нет питания","повторный сбой при p=1");
        foreach (bool load in new[]{true,false})
        {
            var a = new Elevator(1000,0); a.Call(2);
            if(load) a.Load(1); else a.Unload(1);
            Check.True(a.StateName=="Авария","авария: загрузка/разгрузка в движении");
            a.Call(3); a.Load(1); a.Unload(1); a.RestorePower(); a.Advance();
            Check.True(a.StateName=="Авария" && a.CurrentFloor==1 && a.Cargo==0,"авария фиксируется");
        }
        foreach(double value in new[]{0.0,-1,double.NaN,double.PositiveInfinity})
        {
            Check.Throws<ArgumentOutOfRangeException>(()=>e.Load(value),"неверная загрузка");
            Check.Throws<ArgumentOutOfRangeException>(()=>e.Unload(value),"неверная разгрузка");
            Check.Throws<ArgumentOutOfRangeException>(()=>new Elevator(value,0),"неверная грузоподъемность");
        }
        foreach(double p in new[]{-0.1,1.1,double.NaN,double.PositiveInfinity})
            Check.Throws<ArgumentOutOfRangeException>(()=>new Elevator(1000,p),"неверная вероятность");
        Check.Throws<ArgumentOutOfRangeException>(()=>e.Call(0),"нулевой этаж");
        Check.Throws<ArgumentOutOfRangeException>(()=>e.Call(11),"этаж выше здания");
        Check.Throws<ArgumentOutOfRangeException>(()=>new Elevator(1000,0,0),"неверное число этажей");
        Check.True(e.Cargo==0 && e.CurrentFloor==1,"ошибочные аргументы не меняют данные");
        var x=new Elevator(1000,0.5,10,18); var y=new Elevator(1000,0.5,10,18);
        x.Call(10); y.Call(10); bool same=true;
        for(int i=0;i<30;i++)
        {
            x.Advance(); y.Advance();
            same = same && x.StateName==y.StateName && x.CurrentFloor==y.CurrentFloor;
            x.RestorePower(); y.RestorePower();
        }
        Check.True(same,"воспроизводимость вероятностной модели");
        Check.True(x.CurrentFloor==10 && x.StateName=="Покой",
            "прибытие после восстановления питания");
    }
}
