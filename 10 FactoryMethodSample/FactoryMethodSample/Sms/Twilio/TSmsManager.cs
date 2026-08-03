
using FactoryMethodSample.Sms;

public class TSmsManager : ISmsManager
{
    public List<SmsDto> GetList()
    {
        return new List<SmsDto>();
    }

    public void Send(SmsDto sms)
    {
        Console.WriteLine("Send Sms with TSmsManager ...");
    }
}