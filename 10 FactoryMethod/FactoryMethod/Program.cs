var creator = new ConcreteCreator();
Product p;
p = creator.FactoryMethod(-1);
p.Execute();
p = creator.FactoryMethod(0);
p.Execute();
p = creator.FactoryMethod(1);
p.Execute();
Console.ReadKey();
public abstract class Product
{
    public abstract void Execute();
}
public class ConcreteProduct1 : Product
{
    public override void Execute() => Console.WriteLine("ConcreteProduct1.Execute()...");
}
public class ConcreteProduct2 : Product
{
    public override void Execute() => Console.WriteLine("ConcreteProduct2.Execute()...");
}
public class DefaultProduct : Product
{
    public override void Execute() => Console.WriteLine("DefaultProduct.Execute()...");
}
public abstract class Creator
{
    public abstract Product FactoryMethod(int i);
}
public class ConcreteCreator : Creator
{
    public override Product FactoryMethod(int i)
    {
        if (i < 0)
            return new ConcreteProduct1();
        else if (i > 0) 
            return new ConcreteProduct2();
        else
            return new DefaultProduct();
    }
}