namespace CommandSample.Commands
{
    public abstract class Command
    {
        protected ReceiverEditText receiverEditText;
        public Command(ReceiverEditText receiverEditText) => this.receiverEditText=receiverEditText;

        public string CurrentInput;
        public abstract string Execute(string input);
        public abstract string UnExecute(string input);
    }
}
