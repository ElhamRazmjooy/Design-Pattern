namespace Prototype
{
    public class Employee(string name, string department)
    {
        public string Name { get; set; } = name;
        public string Department { get; set; } = department;
        public Employee Clone() => new Employee(Name, Department);
    }
}
