using System.Reflection.Metadata.Ecma335;

namespace CommandSample.Commands
{
    public class ConcreteAddTextToLabel : Command
    {
        public ConcreteAddTextToLabel(ReceiverEditText receiver_EditText) : base(receiver_EditText)
        {
        }
        public override string Execute(string input)
        {
            CurrentInput = input;
            return receiverEditText.AddText(input);
        }
        public override string UnExecute(string input)
        {
            CurrentInput = input;
            return receiverEditText.RemoveText(input);
        }
    }
}
