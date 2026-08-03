new Adapter().Operation();
Console.ReadKey();
public abstract class Target
{
    public abstract void Operation();
}
public class Adaptee
{
    public void SpecificOperation() => Console.WriteLine("Adaptee.SpecificOperation()");
}
public class Adapter : Target
{
    private Adaptee adaptee;
    public Adapter() => adaptee = new Adaptee();
    public override void Operation()
    {
        adaptee.SpecificOperation();
    }
}