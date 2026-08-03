using static Leaf;

IComponent hardDisk = new Leaf("Hard Disk", 100000);
IComponent ram = new Leaf("RAM", 100000);
IComponent cpu = new Leaf("CPU", 200000);
IComponent mouse = new Leaf("Mouse", 50000);
IComponent keyboard = new Leaf("Keyboard", 50000);
IComponent Monitor = new Leaf("Monitor", 400000);

Composite motherBoard = new Composite("MotherBoard", 100000);
Composite Case = new Composite("Case", 70000);
Composite peripherals = new Composite("Peripherals", 0);
Composite computer = new Composite("Computer", 0);

motherBoard.Add(cpu);

Case.Add(hardDisk);

peripherals.Add(mouse);
peripherals.Add(keyboard);

computer.Add(Case);
computer.Add(peripherals);
computer.Add(Monitor);

computer.DisplayPrice();
Console.ReadKey();
public interface IComponent
{
    string Name { get; set; }
    int Price { get; set; }
    int DisplayPrice();
}
public class Leaf : IComponent
{
    public string Name { get ; set ; }
    public int Price { get; set ; }

    public Leaf(string name, int price)
    {
        Name=name;
        Price=price;
    }

    public int DisplayPrice()
    {
        Console.WriteLine(Name + " : " + Price);
        return Price;
    }
    public class Composite : IComponent
    {
        public Composite(string name, int price)
        {
            Name=name;
            Price=price;
        }

        public string Name { get; set; }
        public int Price { get; set; }
        List<IComponent> components = [];
        public int DisplayPrice()
        {
            int sumPrice = Price;
            foreach (var item in components)
            {
                sumPrice += item.DisplayPrice();
            }
            Console.WriteLine(Name + " : " + sumPrice);
            return sumPrice;
        }
        public void Add(IComponent component)
        {
            components.Add(component);
        }
    }
}