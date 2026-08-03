namespace BridgeSample.MailService
{
    public abstract class MailServiceAbstraction
    {
        private readonly IMailServiceImplementor _implementor;
        public MailServiceAbstraction() => _implementor = Implementation.GetImplementor();
        public virtual void Send(EmailInfoDto email) => _implementor.SendEmail(email.Receiver, email.Title, email.Message);
    }
    public class RefinedMailService : MailServiceAbstraction
    {

    }
    public class EmailInfoDto
    {
        public string Receiver { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
    }
}
