namespace Prototype
{
    public interface IPrototype
    {
        IPrototype Clone();
    }
    public class ConcretePrototype1(int age, string name) : IPrototype
    {
        public int Age { get; set; } = age;
        public string Name { get; set; } = name;
        public IPrototype Clone() => (IPrototype)this.MemberwiseClone();
    }
    public class ConcretePrototype2(ConcretePrototype1 concrete) : IPrototype
    {
        public ConcretePrototype1 concrete { get; set; } = concrete;

        public IPrototype Clone()
        {
            var result = (ConcretePrototype2)this.MemberwiseClone();
            result.concrete = (ConcretePrototype1)this.concrete.Clone();
            return result;
        }
    }
}
