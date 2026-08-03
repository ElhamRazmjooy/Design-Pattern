using AbstractFactoryUml;
using AbstractFactoryUml.AbstractFactory;

//IAbstractFactory factory1 = new ConcreteFactory1();
//IAbstractFactory factory2 = new ConcreteFactory2();
//var productA = factory1.CreateProductA();
//var productB = factory1.CreateProductB();
//var product1 = factory2.CreateProductA();
//var product2 = factory2.CreateProductB();
//productA.Execute();
//productB.Execute();
//product1.Execute();
//product2.Execute();
INotificationFactory factory = new AzureFactory();
var email = factory.CreateEmail();
var sms = factory.CreateSms();
email.SendEmail();
sms.SendSms();
Console.ReadLine();
