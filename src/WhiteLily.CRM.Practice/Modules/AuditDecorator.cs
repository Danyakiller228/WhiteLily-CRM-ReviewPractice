using System;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 11: Decorator (5 типов)
    public interface iOrderAction { void execute(int orderId); }
    public class BaseOrderAction : iOrderAction { public void execute(int orderId) => Console.WriteLine("Заказ #" + orderId); }
    public abstract class order_decorator : iOrderAction { protected readonly iOrderAction _inner; protected order_decorator(iOrderAction i) { _inner = i; } public abstract void execute(int orderId); }
    public class AuditDecorator : order_decorator { public AuditDecorator(iOrderAction i) : base(i) { } public override void execute(int id) { Console.WriteLine("[AUDIT]"); _inner.execute(id); } }
    public class TimingDecorator : order_decorator { public TimingDecorator(iOrderAction i) : base(i) { } public override void execute(int id) { _inner.execute(id); Console.WriteLine("[TIME]"); } }
}
