public interface IObserver
{
    void Update(string message);
}
public interface ISubject
{
    void Subscribe(IObserver observer);
    void UnSubscribe(IObserver observer);
    void Notify();
}
public class NewsAgency : ISubject
{
    private readonly List<IObserver> observers = [];
    private string _news = "";
    public void Subscribe(IObserver observer) => observers.Add(observer);
    public void UnSubscribe(IObserver observer) => observers.Remove(observer);
    public void SetNews(string news)
    {
        _news = news;
        Notify();
    }
    public void Notify()
    {
        foreach (var o in observers)
        {
            o.Update(_news);
        }
    }
}
public class Subscriber(string name) : IObserver
{
    private readonly string _name = name;

    public void Update(string message) => Console.WriteLine($"{_name} received: {message}");
}