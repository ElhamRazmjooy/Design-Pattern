Client.RunTemplateMethod(new ConcreteClass1());
Console.ReadLine();
public abstract class AbstractClass
{
    public void TemplateMethod() 
    {
        BaseOperation1();
        RequiredOperation1();
        Hook1();
        BaseOperation2();
        RequiredOperation2();
        Hook2();
    }
    protected void BaseOperation1()
    {
        Console.WriteLine("AbstractClass.BaseOperation1().RUN...");
    }
    protected void BaseOperation2()
    {
        Console.WriteLine("AbstractClass.BaseOperation2().RUN...");
    }
    protected abstract void RequiredOperation1();
    protected abstract void RequiredOperation2();
    protected virtual void Hook1() { }
    protected virtual void Hook2() { }
}
public class ConcreteClass1 : AbstractClass
{
    protected override void RequiredOperation1()
    {
        Console.WriteLine("ConcreteClass1.RequiredOperation1().RUN...");
    }
    protected override void RequiredOperation2()
    {
        Console.WriteLine("ConcreteClass1.RequiredOperation2().RUN...");
    }
    protected override void Hook1()
    {
        Console.WriteLine("ConcreteClass1.Hook1().RUN...");
        base.Hook1();
    }
}
public class ConcreteClass2 : AbstractClass
{
    protected override void RequiredOperation1()
    {
        Console.WriteLine("ConcreteClass2.RequiredOperation1().RUN...");
    }
    protected override void RequiredOperation2()
    {
        Console.WriteLine("ConcreteClass2.RequiredOperation2().RUN...");
    }
}
public class Client
{
    public static void RunTemplateMethod(AbstractClass abstractClass)
    {
        abstractClass.TemplateMethod();
    }
}
