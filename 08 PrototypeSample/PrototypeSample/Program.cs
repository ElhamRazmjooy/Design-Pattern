using PrototypeSample;

var emp1 = new Employee
{
    Name = "Elham", Age = 28, Address = new() { City = "Tehran"}
};
//var emp2 = emp1.ShallowClone();
var emp2 = emp1.DeepClone();
emp2.Name = "Sara";
emp2.Address.City = "Shiraz";
Console.WriteLine(emp1.Name);
Console.WriteLine(emp1.Address.City);
Console.WriteLine(emp2.Name);
Console.WriteLine(emp2.Address.City);
Console.ReadLine();
