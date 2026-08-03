namespace NotificationSample.Notifications
{
    public class WhatsApp : ISendMessage
    {
        public void Send(string text)
        {
            Console.WriteLine(text);
            Console.WriteLine($"Send Message with {nameof(WhatsApp)} class ...");
        }
    }
}
