namespace CommandSample.Commands
{
    public class InvokerEditText
    {
        ReceiverEditText editText = new();
        List<Command> commands = new();
        int current = 0;
        public string ExecuteCommand(string input)
        {
            Command command = new ConcreteAddTextToLabel(editText);
            var result = command.Execute(input);

            commands.Add(command);
            current++;

            return result;
        }
        public string Undo()
        {
            Command command = commands[--current];
            return command.UnExecute(command.CurrentInput);
        }
        public string Redo()
        {
            Command command = commands[current++];
            return command.UnExecute(command.CurrentInput);
        }
    }
}
