namespace Bridge.Bridge.Implementors
{
    public abstract class Implementor
    {
        public abstract void Implementation();
    }
    public class ConcreteImplementor : Implementor
    {
        public override void Implementation() => Console.WriteLine("Run ... ConcreteImplementor.Implementation()");
    }
}
