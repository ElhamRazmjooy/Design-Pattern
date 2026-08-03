#region //uml
//ConcreteSubject concreteSubject = new();
//concreteSubject.Attach(new ConcreteObserver("Observer 1", concreteSubject));
//concreteSubject.Attach(new ConcreteObserver("Observer 2", concreteSubject)); 
//concreteSubject.Attach(new ConcreteObserver("Observer 3", concreteSubject)); 
//concreteSubject.Attach(new ConcreteObserver("Observer 4", concreteSubject));

//var observer = new ConcreteObserver("Observer 5", concreteSubject);
//concreteSubject.Attach(observer);

//concreteSubject.SubjectState = "test";
//concreteSubject.Notify();

//concreteSubject.Detach(observer);
//concreteSubject.SubjectState = "Test 2";
//concreteSubject.Notify();

//Console.ReadLine();

//public abstract class Observer
//{
//    public abstract void Update();
//}
//public abstract class Subject
//{
//    private List<Observer> observers = [];
//    public void Attach(Observer observer) => observers.Add(observer);
//    public void Detach(Observer observer) => observers.Remove(observer);
//    public void Notify()
//    {
//        foreach (var item in observers)
//        {
//            item.Update();
//        }
//    }
//}
//public class ConcreteObserver : Observer
//{
//    public string Name { get; set; }
//    public string ObserverState { get; set; }
//    public ConcreteSubject concreteSubject { get; set; }
//    public ConcreteObserver(string name, ConcreteSubject concreteSubject)
//    {
//        Name = name;
//        this.concreteSubject = concreteSubject;
//    }
//    public override void Update()
//    {
//        ObserverState = concreteSubject.SubjectState;
//        Console.WriteLine($"{Name} ObserverState Updated to : {concreteSubject.SubjectState}");
//    }
//}
//public class ConcreteSubject : Subject
//{
//    public string SubjectState { get; set; }
//}
#endregion
var newsAgency = new NewsAgency();
var e = new Subscriber("Elham");
var b = new Subscriber("Babak");
var z = new Subscriber("Zahra");
newsAgency.Subscribe(e);
newsAgency.Subscribe(b);
newsAgency.Subscribe(z);
newsAgency.SetNews("New .NET 9 Released!");
Console.ReadLine();
