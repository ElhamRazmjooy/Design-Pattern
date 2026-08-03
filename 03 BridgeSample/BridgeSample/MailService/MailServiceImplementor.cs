namespace BridgeSample.MailService
{
    public interface IMailServiceImplementor
    {
        void SendEmail(string receiver, string title, string message);
    }
    public class GmailService : IMailServiceImplementor
    {
        public void SendEmail(string receiver, string title, string message)
        {
            Console.WriteLine($"Email --{title}-- Sent to --{receiver}-- With **{nameof(GmailService)}**");
        }
    }
    public class YahooService : IMailServiceImplementor
    {
        public void SendEmail(string receiver, string title, string message)
        {
            Console.WriteLine($"Email --{title}-- Sent to --{receiver}-- With **{nameof(YahooService)}**");
        }
    }
    public class MyCompanyMailService : IMailServiceImplementor
    {
        public void SendEmail(string receiver, string title, string message)
        {
            Console.WriteLine($"Email --{title}-- Sent to --{receiver}-- With **{nameof(MyCompanyMailService)}**");
        }
    }
}
