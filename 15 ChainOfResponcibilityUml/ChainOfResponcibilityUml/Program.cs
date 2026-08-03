Handler handler1 = new ConcreteHandler1();
Handler handler2 = new ConcreteHandler2();

handler1.SetSuccessor(handler2);

handler1.HandleRequest(10);
handler1.HandleRequest(1000);

Console.ReadLine();

//uml
public abstract class Handler
{
    protected Handler successor;
    public void SetSuccessor(Handler successor) => this.successor = successor;
    public abstract void HandleRequest(int request);
}
public class ConcreteHandler1 : Handler
{
    public override void HandleRequest(int request)
    {
        if (request < 50)
            Console.WriteLine($"ConcreteHandler1: {request}");
        else if (successor != null)
            successor.HandleRequest(request);
    }
}
public class ConcreteHandler2 : Handler
{
    public override void HandleRequest(int request)
    {
        if (request >= 50)
            Console.WriteLine($"ConcreteHandler2: {request}");
        else if (successor != null)
            successor.HandleRequest(request);
    }
}
#region //sample
//CheckTest checkTest = new();
//CreateOrder createOrder = new();
//SendOrderToDriver sendOrderToDriver = new();
//CheckUserActivity checkUserActivity = new();

//checkTest
//    .SetSuccessor(checkUserActivity)
//    .SetSuccessor(createOrder)
//    .SetSuccessor(sendOrderToDriver);

//checkTest.Execute(new RequestContext
//{
//    UserId = 1,
//    Lat = new Point { Lat = 53.3636, Lng = 54.22 },
//    Lng = new Point { Lat = 53.3636, Lng = 54.22 },
//});

//Console.ReadLine();

//public interface IHandler
//{
//    IHandler SetSuccessor(IHandler handler);
//    ResponseContext Execute(RequestContext requestContext);
//}
//public class RequestContext
//{
//    public int UserId { get; set; }
//    public Point Lat { get; set; }
//    public Point Lng { get; set; }
//}
//public class Point
//{
//    public double Lat { get; set; }
//    public double Lng { get; set; }
//}
//public class ResponseContext
//{
//    public bool IsSuccess { get; set; }
//    public string Message { get; set; }
//}
//public abstract class TakeATaxiHandler : IHandler
//{
//    protected IHandler successor;
//    public abstract ResponseContext Execute(RequestContext requestContext);
//    public IHandler SetSuccessor(IHandler handler) => successor = handler;

//}
//public class CreateOrder : TakeATaxiHandler
//{
//    public override ResponseContext Execute(RequestContext requestContext)
//    {
//        bool orderCreated = true;
//        if (orderCreated)
//        {
//            Console.WriteLine("Order Created ...");
//            if (successor != null)
//                return successor.Execute(requestContext);
//        }
//        else { }
//        return new ResponseContext();
//    }
//}
//public class SendOrderToDriver : TakeATaxiHandler
//{
//    public override ResponseContext Execute(RequestContext requestContext)
//    {
//        Console.WriteLine("Send to Driver");
//        if (successor != null)
//            return successor.Execute(requestContext);
//        //else if () { }
//        return new ResponseContext
//        {
//            IsSuccess = true,
//            Message = "Order Created and sent to Driver..."
//        };
//    }
//}
//public class CheckUserActivity : TakeATaxiHandler
//{
//    public override ResponseContext Execute(RequestContext requestContext)
//    {
//        if (requestContext.UserId != 1)
//        {
//            Console.WriteLine("User is NOT Active");
//            return new ResponseContext 
//            { 
//                IsSuccess = false, 
//                Message = "User is NOT Active" 
//            };
//        }
//        else if (successor != null)
//        {
//            Console.WriteLine("User IS Active");
//            return successor.Execute(requestContext);
//        }
//        else return new ResponseContext
//        {
//            IsSuccess = false,
//            Message = "ERROR"
//        };
//    }
//}
//public class CheckTest : TakeATaxiHandler
//{
//    public override ResponseContext Execute(RequestContext requestContext)
//    {
//        Console.WriteLine("TEST IS DONE");
//        if (successor != null)
//            return successor.Execute(requestContext);
//        return new ResponseContext
//        {
//            IsSuccess = false,
//            Message = "ERROR"
//        };
//    }
//}
#endregion
public class User
{
    public bool IsLoggedIn { get; set; } = true;
    public bool EmailConfirmed { get; set; }
    public bool IsAdmin { get; set; }
}