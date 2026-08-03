namespace StrategySample.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Credit { get; set; }
        public void DisplayInfo()
        {
            Console.WriteLine($"Id: {Id} Name:{FirstName + " " + LastName} Credit: {Credit}");
        }
    }
}
