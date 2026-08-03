namespace ProxyUml
{
    public interface ISubject
    {
        void DoAction();
    }
    public class RealSubject : ISubject
    {
        public void DoAction() => Console.WriteLine("RealSubject.DoAction() is Running ...");
    }
    public class Proxy : ISubject
    {
        private ISubject _subject;
        public void DoAction()
        {
            _subject ??= new RealSubject();
            _subject.DoAction();
        }
    }
}
