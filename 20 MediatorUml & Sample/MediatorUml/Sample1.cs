//public enum EventType
//{
//    Click, DoubleClick
//}
//public interface IMediator
//{
//    void Notify(object sender, EventType eventType);
//}
//public class Light
//{
//    public void TurnOn() => Console.WriteLine("Light is ON");
//}
//public class Button
//{
//    private readonly IMediator _mediator;

//    public Button(IMediator mediator) => _mediator=mediator;
//    public void Click()
//    {
//        Console.WriteLine("Button Clicked");
//        _mediator.Notify(this, EventType.DoubleClick);
//    }
//}
//public class HomeMediator : IMediator
//{
//    private readonly Fan _fan;
//    private readonly Light _light;
    
//    public HomeMediator(Light light, Fan fan)
//    {
//        _light=light;
//        _fan=fan;
//    }

//    public void Notify(object sender, EventType eventType)
//    {
//        switch(eventType)
//        {
//            case EventType.Click:
//                _light.TurnOn(); 
//                break;

//            case EventType.DoubleClick:
//                _light.TurnOn();
//                _fan.TurnOn(); 
//                break;
//        }
//    }
//}
//public class Fan
//{
//    public void TurnOn() => Console.WriteLine("Fan is ON");
//}