new Context(new ConcreteStrategyA()).ContextInterface();
new Context(new ConcreteStrategyB()).ContextInterface();
new Context(new ConcreteStrategyC()).ContextInterface();
Console.ReadLine();

public abstract class Strategy
{
    public abstract void AlgorithmInterface();
}
public class ConcreteStrategyA : Strategy
{
    public override void AlgorithmInterface() => Console.WriteLine("ConcreteStrategyA.AlgorithmInterface");
}
public class ConcreteStrategyB : Strategy
{
    public override void AlgorithmInterface() => Console.WriteLine("ConcreteStrategyB.AlgorithmInterface");
}
public class ConcreteStrategyC : Strategy
{
    public override void AlgorithmInterface() => Console.WriteLine("ConcreteStrategyC.AlgorithmInterface");
}
public class Context(Strategy strategy)
{
    private readonly Strategy strategy = strategy;

    public void ContextInterface() => strategy.AlgorithmInterface();
}