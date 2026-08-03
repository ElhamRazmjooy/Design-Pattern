using static Originator;

Originator originator = new();
originator.State = "Green";

CareTaker careTaker = new();
careTaker.Memento = originator.CreateMemento();

originator.State = "Red";
originator.State = "Blue";
originator.State = "Yellow";

originator.SetMemento(careTaker.Memento);

Console.ReadLine();

public class Originator
{
    string state;
    public string State
    {
        get => state;
        set
        {
            state = value;
            Console.WriteLine($"State: {state}");
        }
    }
    public Memento CreateMemento()
    {
        Console.WriteLine("Saved State ...");
        return new Memento(state);
    }
    public void SetMemento(Memento memento)
    {
        Console.WriteLine("Restored State...");
        State = memento.State;
    }
    public class CareTaker
    {
        Memento memento;
        public Memento Memento
        {
            get => memento;
            set
            {
                memento = value;
                Console.WriteLine("CareTaker Set Memento...");
            }
        }
    }
}
public class Memento
{
    string state;

    public Memento(string state) => this.state=state;

    public string State => state;
}
