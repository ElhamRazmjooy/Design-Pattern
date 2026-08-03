using System.Configuration;

namespace BridgeSample.MailService
{
    public static class Implementation
    {
        public static IMailServiceImplementor GetImplementor()
        {
            //string service = "Gmail";
            //if (service == "Gmail")
            //    return new GmailService();
            //else if (service == "Yahoo")
            //    return new YahooService();
            //return new MyCompanyMailService();

            var config = ConfigurationManager.AppSettings;

            switch (config["EmailImplementor"])
            {
                case "Gmail":
                    return new GmailService();
                case "Yahoo":
                    return new YahooService();
            }
            return new MyCompanyMailService();
        }
    }
}
