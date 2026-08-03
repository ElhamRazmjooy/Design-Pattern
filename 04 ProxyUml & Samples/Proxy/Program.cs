//if (1 == 1)
//    new Proxy().DoAction();
//Console.ReadLine();
//public interface ISubject
//{
//    void DoAction();
//}
//public class RealSubject : ISubject
//{
//    public void DoAction()
//    {
//        Console.WriteLine("RealSubject.DoAction() is Running ...");
//    }
//}
//public class Proxy : ISubject
//{
//    private RealSubject _subject;
//    public void DoAction()
//    {
//        if (_subject == null) 
//            _subject = new RealSubject();
//        _subject.DoAction();
//    }
//}

//using Proxy;

//var file = new FileProxy("About Elly.MKV");
//Console.WriteLine("Program Started");
//file.Open();
//Console.WriteLine();
//file.Open();
//using Proxy;

//var service = new UserServiceProxy(true, new UserService());
//service.DeleteUser(5);
using Proxy;

var product = new ProductCacheProxy(new ProductService());
await product.GetAllAsync();
await product.GetAllAsync();


Console.ReadLine();