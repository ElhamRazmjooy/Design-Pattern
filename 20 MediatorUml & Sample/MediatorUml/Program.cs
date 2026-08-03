#region //uml
//ConcreteColleague1 c1 = new();
//ConcreteColleague2 c2 = new();
//ConcreteMediator mediator = new(c1, c2);

//c1.SetMediator(mediator);
//c2.SetMediator(mediator);

//c1.Send("Happy Wife, Happy Life");
//c2.Send("That is FUCKING True");

//Console.ReadLine();

//public abstract class Mediator
//{
//    protected ConcreteColleague1 colleague1;
//    protected ConcreteColleague2 colleague2;
//    public Mediator(ConcreteColleague1 colleague1, ConcreteColleague2 colleague2)
//    {
//        this.colleague1=colleague1;
//        this.colleague2=colleague2;
//    }
//    public abstract void NotifyChange(string message, Colleague colleague);
//}
//public abstract class Colleague
//{
//    protected Mediator mediator;
//    public void SetMediator(Mediator mediator) => this.mediator = mediator;
//    public virtual void Send(string message) => mediator.NotifyChange(message, this);
//}
//public class ConcreteColleague1 : Colleague
//{
//    public override void Send(string message)
//    {
//        Console.WriteLine($"ConcreteColleague1.Send: {message}");
//        base.Send(message);
//    }
//    public void Receive(string message) => Console.WriteLine($"ConcreteColleague1.Receive: {message}");
//}
//public class ConcreteColleague2 : Colleague
//{
//    public override void Send(string message)
//    {
//        Console.WriteLine($"ConcreteColleague2.Send: {message}");
//        base.Send(message);
//    }
//    public void Receive(string message) => Console.WriteLine($"ConcreteColleague1.Receive: {message}");
//}
//public class ConcreteMediator : Mediator
//{
//    public ConcreteMediator(ConcreteColleague1 colleague1, ConcreteColleague2 colleague2) : base(colleague1, colleague2)
//    {
//    }

//    public override void NotifyChange(string message, Colleague colleague)
//    {
//        if (colleague == colleague1)
//            colleague2.Receive(message);
//        else
//            colleague1.Receive(message);
//    }
//}

//new Button(new HomeMediator(new Light(), new Fan())).Click();
#endregion
var mediator = new LoginMediator();
var username = new UsernameTextBox(mediator);
var password = new PasswordTextBox(mediator);
var button = new LoginButton();
var rememberMe = new RememberMeCheckBox(mediator);

mediator.Username = username;
mediator.Password = password;
mediator.Button = button;
mediator.RememberMe = rememberMe;

username.EnterText("Elham");
password.EnterText("123456");

rememberMe.Check();
rememberMe.UnCheck();

Console.ReadLine();