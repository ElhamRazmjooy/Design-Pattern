//Receiver receiver = new();
//Command command = new ConcreteCommand(receiver);
//Invoker invoker = new();


//invoker.SetCommand(command);
//invoker.ExecuteCommand();


//Console.ReadLine();

//public class Receiver
//{
//    public void Action() => Console.WriteLine("Receiver.Action() is RUNNING ...");
//}
//public abstract class Command
//{
//    protected Receiver receiver;
//    public Command(Receiver receiver) => this.receiver = receiver;
//    public abstract void Execute();
//}

//public class ConcreteCommand : Command
//{
//    public ConcreteCommand(Receiver receiver) : base(receiver)
//    {
//    }
//    public override void Execute() => receiver.Action();
//}
//public class Invoker
//{
//    private Command command;
//    public void SetCommand(Command command) => this.command = command;
//    public void ExecuteCommand() => command.Execute();
//}
var command = new ConcreteCommand(new Receiver());
var invoker = new Invoker();
invoker.SetCommand(command);
invoker.ExecuteCommand();
Console.ReadLine();