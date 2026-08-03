namespace FactoryMethodSample.Sms
{
    public interface ISmsManager
    {
        void Send(SmsDto sms);
        List<SmsDto> GetList();
    }
    public class SmsDto
    {
        public string Receiver { get; set; }
        public string Message { get; set; }
        public string Sender { get; set; }
    }
}
