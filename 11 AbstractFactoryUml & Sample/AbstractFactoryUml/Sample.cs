namespace AbstractFactoryUml
{
    public interface IEmailService
    {
        void SendEmail();
    }
    public interface ISmsService
    {
        void SendSms();
    }
    public class TwilioEmailService : IEmailService
    {
        public void SendEmail() => Console.WriteLine("TwilioEmailService");
    }
    public class TwilioSmsService : ISmsService
    {
        public void SendSms() => Console.WriteLine("TwilioSmsService");
    }
    public class AzureEmailService : IEmailService
    {
        public void SendEmail() => Console.WriteLine("AzureEmailService");
    }
    public class AzureSmsService : ISmsService
    {
        public void SendSms() => Console.WriteLine("AzureSmsService");
    }
    public interface INotificationFactory
    {
        IEmailService CreateEmail();
        ISmsService CreateSms();
    }
    public class TwilioFactory : INotificationFactory
    {
        public IEmailService CreateEmail() => new TwilioEmailService();
        public ISmsService CreateSms() => new TwilioSmsService();
    }
    public class AzureFactory : INotificationFactory
    {
        public IEmailService CreateEmail() => new AzureEmailService();
        public ISmsService CreateSms() => new AzureSmsService();
    }
}