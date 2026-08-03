//var service1 = new ConcretePrototype1(1376, "Elham");
////var service2 = (ConcretePrototype1)service1.Clone();

////Console.WriteLine(service1.Property1);
////Console.WriteLine(service2.Property1);
////Console.WriteLine(service1 == service2);

////var serviceComplex1 = new ConcretePrototype2(service1);
////var serviceComplex2 = (ConcretePrototype2)serviceComplex1.Clone();

//var serviceComplex1 = new ConcretePrototype2(service1);
//var serviceComplex2 = (ConcretePrototype2)serviceComplex1.Clone();

//Console.WriteLine(serviceComplex1.myAppService.Property1);
//Console.WriteLine(serviceComplex2.myAppService.Property2);
////Console.WriteLine(serviceComplex2.myAppService.Property1);
//Console.WriteLine(serviceComplex2 == serviceComplex1);
//Console.WriteLine(serviceComplex1 == serviceComplex1);

////Console.WriteLine(serviceComplex1.myApplicationService.Property1);
////Console.WriteLine(serviceComplex2.myApplicationService.Property1);
////Console.WriteLine(serviceComplex2 == serviceComplex1);
////Console.WriteLine(serviceComplex1 == serviceComplex1);


//Console.ReadKey();

//public interface IPrototype
//{
//    IPrototype Clone();
//}
//public class ConcretePrototype1 : IPrototype
//{
//    public ConcretePrototype1(int property1, string property2)
//    {
//        Property1=property1;
//        Property2=property2;
//    }

//    public int Property1 { get; set; }
//    public string Property2 { get; set; }
//    public IPrototype Clone()
//    {
//        return (IPrototype)this.MemberwiseClone();
//    }
//}
//public class ConcretePrototype2 : IPrototype
//{
//    public ConcretePrototype2(ConcretePrototype1 myAppService)
//    {
//        this.myAppService=myAppService;
//    }

//    public ConcretePrototype1 myAppService { get; set; }
//    public IPrototype Clone()
//    {
//        var result = (ConcretePrototype2)this.MemberwiseClone();
//        result.myAppService = (ConcretePrototype1)this.myAppService.Clone();
//        return (IPrototype)result;
//    }
//}
using Prototype;

var service1 = new ConcretePrototype1(28, "Elham");
var service2 = (ConcretePrototype1)service1.Clone();
Console.WriteLine(service1.Age);
Console.WriteLine(service2.Age);
Console.WriteLine(service1 == service2);
Console.WriteLine("-----");
var service3 = new ConcretePrototype2(service1);
var service4 = (ConcretePrototype2)service3.Clone();
Console.WriteLine(service3.concrete.Name);
Console.WriteLine(service4.concrete.Name);
Console.WriteLine(service3 == service4);
Console.WriteLine(service4 == service4);
Console.WriteLine("-----");
var emp1 = new Employee("Ali", "IT");
var emp2 = emp1.Clone().Name = "Sara";
Console.WriteLine(emp1.Name);
Console.WriteLine(emp2);
Console.WriteLine("-----");
var p1 = new Person("Ali", new Address() { City = "Tehran"});
var p2 = p1.Clone().Address.City = "Shiraz";
Console.WriteLine(p1.Address.City);
Console.WriteLine(p2);
Console.Read();