using System.Net;

//string source = new WebClient().DownloadString("https://www.google.com");

string source = new WebClientDecorator(new WebClient()).DownloadString("https://www.google.com");

Console.WriteLine("Hello World!");

public class WebClientDecorator : WebClient
{
    private readonly WebClient _webClient;
    public WebClientDecorator(WebClient webClient)
    {
        _webClient = webClient;   
    }
    public string DownloadString(string address)
    {
        if (address.StartsWith("https://www.bugeto.net"))
            return _webClient.DownloadString(address);
        return string.Empty;
    }
}