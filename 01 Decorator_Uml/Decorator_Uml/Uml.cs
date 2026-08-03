namespace Decorator_Uml
{
    public abstract class Component
    {
        public abstract void Operation();
    }
    public class ConcreteComponent : Component
    {
        public override void Operation()
        {
            Console.WriteLine("ConcreteComponent.Operation()...");
        }
    }
    public abstract class Decorator : Component 
    {
        private readonly Component _component;
        public Decorator(Component component) => _component=component;
        public override void Operation() => _component.Operation();
    }
    public class ConcreteDecorator : Decorator
    {
        public ConcreteDecorator(Component component) : base(component)
        {
            if (component is not ConcreteDecorator)
            {

            }
        }
        public override void Operation()
        {
            base.Operation();
            NewFeature();
        }
        public void NewFeature() => Console.WriteLine("This Is New Feature...");
    }
    public class SendEmail
    {
        public void Send() => Console.WriteLine("Email Sent ...");
    }
    public class SendEmailDecorator : SendEmail
    {
        private readonly SendEmail _sendEmail;

        public SendEmailDecorator(SendEmail sendEmail) => _sendEmail=sendEmail;
        public void Send()
        {
            _sendEmail.Send();
            SaveLog();
        }
        private void SaveLog()
        {
            Console.WriteLine("Log Saved...");
        }
    }
}
