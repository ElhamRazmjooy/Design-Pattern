namespace Prototype
{
    public class Address
    {
        public string City { get; set; }
    }
    public class Person(string name, Address address)
    {
        public string Name { get; set; } = name;
        public Address Address { get; set; } = address;
        public Person Clone() => new Person(Name, Address)
        {
            Name = Name,
            Address = new() { City = Address.City }
        };
    }
    
}
