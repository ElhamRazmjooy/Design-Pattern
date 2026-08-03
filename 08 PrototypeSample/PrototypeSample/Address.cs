namespace PrototypeSample
{
    public class Address
    {
        public string City { get; set; }
    }
    public class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Address Address { get; set; }
        public Employee ShallowClone()
        {
            return (Employee)this.MemberwiseClone();
        }
        public Employee DeepClone()
        {
            return new Employee
            {
                Name = this.Name,
                Age = this.Age,
                Address = new Address
                {
                    City = this.Address.City
                }
            };
        }
    }
}
