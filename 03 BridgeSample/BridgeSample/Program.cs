using BridgeSample.MailService;


new RefinedMailService().Send(new EmailInfoDto 
{
    Receiver = "bugeto@gmail.com",
    Title = "Alert Mail",
    Message = "this is a message from My app",
});
Console.ReadLine();