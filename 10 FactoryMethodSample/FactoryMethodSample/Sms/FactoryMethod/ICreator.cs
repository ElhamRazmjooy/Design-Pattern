using FactoryMethodSample.Sms;

public interface ICreator
{
    ISmsManager FactoryMethod();
}
public class Creator : ICreator
{
    public ISmsManager FactoryMethod()
    {
        string config = "KNSmsManager";
        if (config == "KNSmsManager")
            return new KNSmsManager();
        else
            return new TSmsManager();
    }
}