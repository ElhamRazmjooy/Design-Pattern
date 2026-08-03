FlyweightFactory factory = new();
var obj1 = factory.GetFlyweight("test 1");
var obj2 = factory.GetFlyweight("test 2");
var obj3 = factory.GetFlyweight("test 1");

obj1.Operation("Sample 1 extrinsic state");
obj2.Operation("Sample 2 extrinsic state");
obj3.Operation("Sample 3 extrinsic state");

UnSharedConcreteFlyweight flyweights = new(new Flyweight[]
{
    factory.GetFlyweight("test 1"),
    factory.GetFlyweight("test 2"),
    factory.GetFlyweight("test 3"),
    factory.GetFlyweight("test 4"),
});

flyweights.Operation("extrinsic ----> UnSharedConcreteFlyweight");

Console.ReadLine();

public abstract class Flyweight
{
    public abstract void Operation(string extrinsicState);
}
public class ConcreteFlyweight : Flyweight
{
    private string intrinsicState;

    public ConcreteFlyweight(string intrinsicState) => this.intrinsicState=intrinsicState;

    public override void Operation(string extrinsicState) => Console.WriteLine("ConcreteFlyweight.Operation('" + intrinsicState + "'): " + extrinsicState+ "");
}
public class FlyweightFactory
{
    private Dictionary<string, Flyweight> flyweights = new();
    public Flyweight GetFlyweight(string key)
    {
        Flyweight flyweight = null;
        if (flyweights.TryGetValue(key, out flyweight)) { }
        else
        {
            flyweights.Add(key, new ConcreteFlyweight(key));
        }
        return flyweights[key];
    }
}
public class UnSharedConcreteFlyweight : Flyweight
{
    private IEnumerable<Flyweight> flyweights;
    public UnSharedConcreteFlyweight(IEnumerable<Flyweight> flyweights) => this.flyweights=flyweights;
    public override void Operation(string extrinsicState)
    {
        Console.WriteLine("UnSharedConcreteFlyweight.Operation()");
        foreach (var item in flyweights)
        {
            item.Operation(extrinsicState);
        }
    }
}
