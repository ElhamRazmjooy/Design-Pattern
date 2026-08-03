using FactoryMethodSample.Sms;

ISmsManager sms;
ICreator creator = new Creator();
sms = creator.FactoryMethod();
sms.Send(new SmsDto 
{
    Receiver = "09361974602",
    Message = "Hey Love"
});
Console.ReadLine();