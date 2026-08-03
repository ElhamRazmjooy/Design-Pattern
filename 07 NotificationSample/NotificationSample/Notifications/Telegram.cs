namespace NotificationSample.Notifications
{
    public class Telegram : ISendMessage
    {
        public void Send(string text)
        {
            Console.WriteLine(text);
            Console.WriteLine($"Send Message with {nameof(Telegram)} class ...");
        }
    }
}
