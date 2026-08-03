
SoldierFactory factory = new();
for (int i = 0; i<1000000; i++)
{
    var temp = factory.GetSoldier("Sarbaz");
    temp.Render(10, 20, 30, i);
}
//List<SoldierFlyweight> soldiers = new();
//for (int i = 0; i<1000000; i++)
//{
//    var temp = new ConcreteSoldierFlyweight
//    {
//        SoldierType = "Sarbaz"
//    };
//    temp.Render(10, 20, 30, i);
//    soldiers.Add(temp);
//}
Console.ReadKey();
public abstract class SoldierFlyweight
{
    public string SoldierType { get; set; }
    public abstract void Render(int x, int y, int z, int number);
    public void SetSoldierType(string soldierType) => this.SoldierType = soldierType;
}
public class ConcreteSoldierFlyweight : SoldierFlyweight
{
    public override void Render(int x, int y, int z, int number) => Console.WriteLine(
        $"SoldierType --> {SoldierType}" +
            $"Show in Location --> x: {x} y: {y} z: {z}" +
                $" Number --> {number}");
}
public class SoldierFactory
{
    private static Dictionary<string, SoldierFlyweight> flyweights = new();
    public SoldierFlyweight GetSoldier(string soldierType) 
    {
        SoldierFlyweight soldierFlyweight = null;
        if (flyweights.TryGetValue(soldierType, out soldierFlyweight)) { }
        else
        {
            ConcreteSoldierFlyweight concrete = new();
            concrete.SetSoldierType(soldierType);
            flyweights.Add(soldierType, concrete);
        }
        return flyweights[soldierType];
    }
}
