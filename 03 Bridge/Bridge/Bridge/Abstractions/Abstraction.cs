using Bridge.Bridge.Implementors;

namespace Bridge.Bridge.Abstractions
{
    public abstract class Abstraction
    {
        private Implementor _implementor;
        public Abstraction() => _implementor = new ConcreteImplementor();
        public virtual void Function() => _implementor.Implementation();
    }
    public class RefinedAbstraction : Abstraction
    {

    }
}
